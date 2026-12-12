using System;
using System.IO;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ICSharpCode.AvalonEdit;
using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Highlighting;
using Qingye.Core;
namespace Qingye.UI
{
    public class EditorPane : Border
    {
        TextEditor editor;readonly Grid grid;string displayedIcon;
        internal double Zoom=1;
        internal event Action<int> ZoomRequested;
        public TextEditor Editor { get { EnsureEditor(); return editor; } }
        internal bool IsEditorCreated { get { return editor!=null; } }
        internal event Action EditorCreated;
        public Document BoundDocument { get; private set; }
        public string PaneId { get; private set; }
        public event Action<EditorPane> Activated;
        readonly FrameworkElement emptyHint=EmptyState();
        // Blank-document invitation: one sentence, three keys, and what happens on close.
        static FrameworkElement EmptyState()
        {
            var panel=new StackPanel{Margin=new Thickness(56,80,32,0),VerticalAlignment=VerticalAlignment.Top,HorizontalAlignment=HorizontalAlignment.Left,IsHitTestVisible=false,MaxWidth=520};
            var title=new TextBlock{Text="打开一份文件，或直接开始输入",FontSize=21,FontWeight=FontWeights.SemiBold,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,0,0,22)};
            title.SetResourceReference(TextBlock.ForegroundProperty,"TextBrush");panel.Children.Add(title);
            var keys=new Grid();keys.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});keys.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
            string[][] rows={new[]{"Ctrl+O","打开文件"},new[]{"Ctrl+P","快速打开"},new[]{"Ctrl+Shift+P","全部命令"}};
            for(int i=0;i<rows.Length;i++)
            {
                keys.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
                var key=Theme.Key(rows[i][0]);key.Margin=new Thickness(0,0,16,10);Grid.SetRow(key,i);keys.Children.Add(key);
                var label=Theme.Caption(rows[i][1],"MutedBrush",14);label.VerticalAlignment=VerticalAlignment.Center;label.Margin=new Thickness(0,0,0,10);Grid.SetRow(label,i);Grid.SetColumn(label,1);keys.Children.Add(label);
            }
            panel.Children.Add(keys);
            var note=Theme.Caption("也可以把文件直接拖进窗口。关闭窗口后，本次打开的文件列表不会保留。","FaintBrush",12.5);note.Margin=new Thickness(0,18,0,0);panel.Children.Add(note);
            return panel;
        }
        string appliedFamily,appliedTheme,appliedAccent;
        readonly TextBlock title;
        readonly TextBlock language;
        readonly ContentControl fileSymbol=new ContentControl{Width=18,Height=20,Margin=new Thickness(0,0,10,0),VerticalAlignment=VerticalAlignment.Center};
        readonly Dictionary<Document,TextDocument> buffers;
        readonly Action changed;
        readonly RowDefinition headerRow;
        readonly FrameworkElement headerElement,headerLine;
        Point dragStart;bool pressed;
        public EditorPane(string paneId,Dictionary<Document,TextDocument> shared,Action onChanged,Action<string> placement,bool deferEditor=false)
        {
            PaneId=paneId;buffers=shared;changed=onChanged;BorderThickness=new Thickness(0);SetResourceReference(BorderBrushProperty,"LineBrush");SetResourceReference(BackgroundProperty,"SurfaceBrush");
            grid=new Grid();headerRow=new RowDefinition{Height=new GridLength(36)};grid.RowDefinitions.Add(headerRow);grid.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});grid.RowDefinitions.Add(new RowDefinition());Child=grid;
            var header=new DockPanel{LastChildFill=true,Margin=new Thickness(10,0,6,0),Tag=paneId};Grid.SetRow(header,0);grid.Children.Add(header);
            headerElement=header;
            var grip=Theme.Icon("\uE784",14);grip.Margin=new Thickness(0,0,8,0);grip.SetResourceReference(Control.ForegroundProperty,"FaintBrush");header.Children.Add(grip);
            header.Children.Add(fileSymbol);
            var menu=Theme.Button("\uE712","",delegate{});menu.Width=28;menu.Height=26;menu.MinHeight=0;Theme.Tint(menu,"MutedBrush");DockPanel.SetDock(menu,Dock.Right);header.Children.Add(menu);
            var context=new ContextMenu();context.Items.Add(Theme.Menu("代码上下排列",delegate{placement("vertical");}));context.Items.Add(Theme.Menu("代码左右排列",delegate{placement("horizontal");}));context.Items.Add(Theme.Menu("交换两个文件",delegate{placement("swap");}));context.Items.Add(Theme.Menu("只保留一栏",delegate{placement("single");}));menu.Click+=delegate{context.PlacementTarget=menu;context.IsOpen=true;};
            language=new TextBlock{FontSize=11,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(12,0,0,0)};language.SetResourceReference(TextBlock.ForegroundProperty,"MutedBrush");DockPanel.SetDock(language,Dock.Right);header.Children.Add(language);
            title=new TextBlock{Text="未命名",VerticalAlignment=VerticalAlignment.Center,FontWeight=FontWeights.SemiBold,TextTrimming=TextTrimming.CharacterEllipsis};header.Children.Add(title);
            var line=Theme.Line();headerLine=line;Grid.SetRow(line,1);grid.Children.Add(line);
            if(!deferEditor)EnsureEditor();
            header.MouseLeftButtonDown+=delegate(object sender,MouseButtonEventArgs e){dragStart=e.GetPosition(header);pressed=true;};
            header.MouseLeftButtonUp+=delegate{pressed=false;};
            header.MouseMove+=delegate(object sender,MouseEventArgs e){if(pressed && e.LeftButton==MouseButtonState.Pressed && (e.GetPosition(header)-dragStart).Length>7){pressed=false;DragDrop.DoDragDrop(header,new DataObject("QingyePane",paneId),DragDropEffects.Move);}};
            header.ToolTip="拖动标题调整位置；右侧菜单可切换排列";
        }
        void EnsureEditor()
        {
            if(editor!=null)return;
            editor=new TextEditor{FontSize=15,ShowLineNumbers=true,WordWrap=true,Padding=new Thickness(16,12,16,10),HorizontalScrollBarVisibility=ScrollBarVisibility.Auto,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};
            Editor.SetResourceReference(Control.BackgroundProperty,"SurfaceBrush");Editor.SetResourceReference(Control.ForegroundProperty,"TextBrush");Editor.SetResourceReference(TextEditor.LineNumbersForegroundProperty,"FaintBrush");
            Editor.Options.EnableHyperlinks=false;Editor.Options.EnableEmailHyperlinks=false;Editor.Options.IndentationSize=4;Editor.Options.ConvertTabsToSpaces=false;
            Editor.TextArea.SelectionCornerRadius=2;Editor.TextArea.Caret.PositionChanged+=delegate{if(Activated!=null && Editor.IsKeyboardFocusWithin)Activated(this);};
            Editor.TextArea.SelectionChanged+=delegate{if(Activated!=null && Editor.IsKeyboardFocusWithin)Activated(this);};
            Editor.GotKeyboardFocus+=delegate{if(Activated!=null)Activated(this);};Grid.SetRow(Editor,2);grid.Children.Add(Editor);Grid.SetRow(emptyHint,2);grid.Children.Add(emptyHint);
            WheelScroll.Attach(Editor);
            CodeEditing.Attach(Editor);
            Editor.TextArea.PreviewMouseWheel+=delegate(object sender,MouseWheelEventArgs e)
            {
                if((Keyboard.Modifiers&ModifierKeys.Control)==0)return;
                e.Handled=true;
                var handler=ZoomRequested;
                if(handler!=null)handler(e.Delta>0?1:-1);
            };
            var created=EditorCreated;if(created!=null)created();
        }
        public void Bind(Document doc)
        {
            BoundDocument=doc;TextDocument buffer;
            if(!buffers.TryGetValue(doc,out buffer))
            {
                buffer=new TextDocument(doc.Text);buffer.UndoStack.MarkAsOriginalFile();buffers.Add(doc,buffer);
                buffer.TextChanged+=delegate{doc.Modified=!buffer.UndoStack.IsOriginalFile;changed();};
                buffer.UndoStack.PropertyChanged+=delegate(object sender,System.ComponentModel.PropertyChangedEventArgs e){if(e.PropertyName=="IsOriginalFile"){doc.Modified=!buffer.UndoStack.IsOriginalFile;changed();}};
            }
            Editor.Document=buffer;Editor.IsReadOnly=doc.IsReadOnly;UpdateTitle();UpdateEmptyHint();
            string extension=FilePresentation.Extension(doc);
            string icon=FilePresentation.For(doc).Icon;if(displayedIcon!=icon){var symbol=new IconView(icon,15);symbol.SetResourceReference(Control.ForegroundProperty,"MutedBrush");fileSymbol.Content=symbol;displayedIcon=icon;}
            Editor.SyntaxHighlighting=doc.ByteLength>20L*1024*1024 || doc.Kind!=DocumentKind.Text?null:SyntaxDefinition.For(extension);
            SyntaxDefinition.UseTheme(Editor.SyntaxHighlighting);
            CodeEditing.Configure(Editor,extension);
            language.Text=doc.Kind==DocumentKind.Text?FilePresentation.For(doc).Name:"只读";
        }
        internal void UpdateEmptyHint(){emptyHint.Visibility=editor!=null&&BoundDocument!=null&&BoundDocument.Path==null&&!editor.IsReadOnly&&editor.Document!=null&&editor.Document.TextLength==0?Visibility.Visible:Visibility.Collapsed;}
        public void UpdateTitle(){if(BoundDocument!=null)title.Text=BoundDocument.Title+(BoundDocument.IsDirty?"  •":"");}
        public void Unbind(){emptyHint.Visibility=Visibility.Collapsed;BoundDocument=null;if(editor!=null){editor.Document=null;editor.IsReadOnly=true;}title.Text="";language.Text="";fileSymbol.Content=null;displayedIcon=null;}
        public void Apply(Settings settings)
        {
            if(editor==null)return;
            bool prose=settings.FileAwareDefaults && BoundDocument!=null && FilePresentation.For(BoundDocument).Prose;string family=prose?"Segoe UI":settings.FontFamily;
            bool redraw=appliedTheme!=settings.Theme||appliedAccent!=settings.Accent;
            appliedTheme=settings.Theme;appliedAccent=settings.Accent;
            if(appliedFamily!=family){Editor.FontFamily=EditorFonts.Compose(family);appliedFamily=family;redraw=true;}
            Editor.FontSize=(settings.FontSize+(prose?1:0))*Zoom;
            Editor.WordWrap=(settings.FileAwareDefaults?prose:settings.Wrap) && (BoundDocument==null || BoundDocument.ByteLength<=20L*1024*1024 && (Editor.Document.TextLength<65536 || Editor.Document.GetText(0,65536).IndexOf('\n')>=0));Editor.ShowLineNumbers=settings.LineNumbers && !prose;
            Editor.Padding=prose?new Thickness(28,24,28,24):new Thickness(8,14,16,14);StyleMargins();
            Editor.TextArea.TextView.CurrentLineBackground=TryFindResource("EditorLineHighlight") as System.Windows.Media.Brush;
            Editor.TextArea.SelectionBrush=TryFindResource("SelectionBrush") as System.Windows.Media.Brush ?? System.Windows.Media.Brushes.Transparent;
            Editor.TextArea.SelectionForeground=null;Editor.TextArea.SelectionBorder=null;
            Editor.TextArea.TextView.CurrentLineBorder=new System.Windows.Media.Pen(System.Windows.Media.Brushes.Transparent,0);
            Editor.TextArea.Caret.CaretBrush=TryFindResource("AccentBrush") as System.Windows.Media.Brush;
            if(redraw)Editor.TextArea.TextView.Redraw();
        }
        // Line numbers sit in a quiet gutter: no dotted rule, a little air before the text.
        void StyleMargins()
        {
            foreach(var margin in Editor.TextArea.LeftMargins)
            {
                var rule=margin as System.Windows.Shapes.Line;if(rule!=null){rule.Stroke=System.Windows.Media.Brushes.Transparent;rule.Margin=new Thickness(0,0,10,0);}
                var numbers=margin as ICSharpCode.AvalonEdit.Editing.LineNumberMargin;if(numbers!=null)numbers.Margin=new Thickness(6,0,4,0);
            }
        }
        public void ShowHeader(bool visible){headerRow.Height=new GridLength(visible?40:0);headerElement.Visibility=headerLine.Visibility=visible?Visibility.Visible:Visibility.Collapsed;}
    }
}
