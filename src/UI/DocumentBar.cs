using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shell;
using System.Diagnostics;
using ICSharpCode.AvalonEdit.Document;
using Qingye.Core;

namespace Qingye.UI
{
    // The current file's identity and its view tabs. On wide windows it lives inside
    // the title bar (Toolbar decides); otherwise it is its own slim row.
    internal sealed class DocumentBar : UserControl
    {
        readonly MainWindow owner;
        Document displayedDocument;string displayedTitle,displayedPath,displayedLayout,displayedIcon;DocumentKind displayedKind;bool displayedDirty;
        readonly Border frame;
        readonly Grid documentBar;
        readonly DockPanel fileInfo;
        readonly StackPanel viewActions;
        readonly StackPanel segments=new StackPanel{Orientation=Orientation.Horizontal};
        readonly TextBlock documentName=new TextBlock(),documentType=new TextBlock(),dirtyMark=new TextBlock();
        readonly ContentControl documentIcon=new ContentControl{Focusable=false,IsTabStop=false};
        internal readonly Button readViewButton,sourceViewButton,splitViewButton,wysiwygButton,systemOpenButton,sideButton;
        bool merged;
        internal bool Merged{get{return merged;}set{merged=value;Resize(owner.ActualWidth);}}
        internal DocumentBar(MainWindow window)
        {
            owner=window;
            HorizontalContentAlignment=HorizontalAlignment.Stretch;
            VerticalContentAlignment=VerticalAlignment.Stretch;
            documentBar=new Grid();
            documentBar.ColumnDefinitions.Add(new ColumnDefinition());
            documentBar.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
            documentBar.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
            documentBar.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
            frame=new Border{Child=documentBar,BorderThickness=new Thickness(0,0,0,1)};
            frame.SetResourceReference(Border.BorderBrushProperty,"LineBrush");
            Content=frame;

            fileInfo=new DockPanel{Margin=new Thickness(0,0,12,0),LastChildFill=true,VerticalAlignment=VerticalAlignment.Center};
            sideButton=Theme.Button("panel-left","",delegate
            {
                owner.ToggleSidePanel();
            });
            sideButton.Width=30;sideButton.Height=30;sideButton.MinHeight=0;sideButton.Padding=new Thickness(0);
            sideButton.Margin=new Thickness(0,0,10,0);
            sideButton.ToolTip="文件与大纲  Ctrl+Shift+B";
            System.Windows.Automation.AutomationProperties.SetName(sideButton,"文件与大纲");
            Theme.Tint(sideButton,"MutedBrush");
            WindowChrome.SetIsHitTestVisibleInChrome(sideButton,true);
            DockPanel.SetDock(sideButton,Dock.Left);
            fileInfo.Children.Add(sideButton);
            documentIcon.Width=16;
            documentIcon.Margin=new Thickness(0,0,9,0);
            documentIcon.VerticalAlignment=VerticalAlignment.Center;
            DockPanel.SetDock(documentIcon,Dock.Left);
            fileInfo.Children.Add(documentIcon);
            var fileText=new StackPanel{Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center};
            documentName.FontSize=13;
            documentName.FontWeight=FontWeights.SemiBold;
            documentName.TextTrimming=TextTrimming.CharacterEllipsis;
            documentName.VerticalAlignment=VerticalAlignment.Center;
            dirtyMark.Text="●";dirtyMark.FontSize=8;dirtyMark.Margin=new Thickness(6,1,0,0);dirtyMark.VerticalAlignment=VerticalAlignment.Center;dirtyMark.Visibility=Visibility.Collapsed;dirtyMark.ToolTip="有未保存的修改";
            dirtyMark.SetResourceReference(TextBlock.ForegroundProperty,"AccentBrush");
            documentType.FontSize=12;
            documentType.Margin=new Thickness(10,0,0,0);
            documentType.TextTrimming=TextTrimming.CharacterEllipsis;
            documentType.VerticalAlignment=VerticalAlignment.Center;
            documentType.SetResourceReference(TextBlock.ForegroundProperty,"MutedBrush");
            fileText.Children.Add(documentName);
            fileText.Children.Add(dirtyMark);
            fileText.Children.Add(documentType);
            fileInfo.Children.Add(fileText);
            documentBar.Children.Add(fileInfo);

            viewActions=new StackPanel{Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Stretch};
            Grid.SetColumn(viewActions,1);
            documentBar.Children.Add(viewActions);
            viewActions.Children.Add(segments);
            readViewButton=Theme.Button(null,"阅读",delegate
            {
                owner.SetViewMode("reader");
            });
            sourceViewButton=Theme.Button(null,"源码",delegate
            {
                owner.SetViewMode("single");
            });
            splitViewButton=Theme.Button(null,"对照",delegate
            {
                owner.SetViewMode("preview");
            });
            wysiwygButton=Theme.Button(null,"编辑",delegate
            {
                owner.SetViewMode("wysiwyg");
            });
            readViewButton.ToolTip="阅读排版  Ctrl+E";
            sourceViewButton.ToolTip="文本与源码  Ctrl+E";
            splitViewButton.ToolTip="源码与预览对照  Ctrl+Shift+V";
            wysiwygButton.ToolTip="原位编辑（Markdown）Ctrl+Shift+E";
            foreach(var button in new[]{readViewButton,sourceViewButton,splitViewButton,wysiwygButton})
            {
                button.SetResourceReference(FrameworkElement.StyleProperty,"TabButton");
                button.MinHeight=0;
                button.VerticalAlignment=VerticalAlignment.Stretch;
                WindowChrome.SetIsHitTestVisibleInChrome(button,true);
                segments.Children.Add(button);
            }
            owner.RegisterName("ReadViewButton",readViewButton);
            owner.RegisterName("SourceViewButton",sourceViewButton);
            owner.RegisterName("SplitViewButton",splitViewButton);
            systemOpenButton=Theme.Button("arrow-up-right","",delegate
            {
                if(owner.Current!=null && owner.Current.Path!=null && File.Exists(owner.Current.Path))try
                {
                    Process.Start(owner.Current.Path);
                }
                catch(Exception ex)
                {
                    owner.SetNotice("无法用系统软件打开："+ex.Message);
                }
            });
            systemOpenButton.ToolTip="使用系统关联软件打开";
            systemOpenButton.Margin=new Thickness(6,0,0,0);
            systemOpenButton.VerticalAlignment=VerticalAlignment.Center;
            System.Windows.Automation.AutomationProperties.SetName(systemOpenButton,"使用系统关联软件打开");
            Theme.Tint(systemOpenButton,"MutedBrush");
            WindowChrome.SetIsHitTestVisibleInChrome(systemOpenButton,true);
            viewActions.Children.Add(systemOpenButton);
        }
        internal object FileIcon{get{return documentIcon.Content;}}
        internal void Update(Document doc)
        {
            var Appearance=owner.Appearance;
            if(Object.ReferenceEquals(displayedDocument,doc)&&displayedTitle==doc.Title&&displayedPath==doc.Path&&displayedKind==doc.Kind&&displayedDirty==doc.IsDirty&&displayedLayout==Appearance.Layout)return;
            displayedDocument=doc;displayedTitle=doc.Title;displayedPath=doc.Path;displayedKind=doc.Kind;displayedDirty=doc.IsDirty;displayedLayout=Appearance.Layout;
            var profile=FilePresentation.For(doc);
            documentName.Text=doc.Title;
            dirtyMark.Visibility=doc.IsDirty?Visibility.Visible:Visibility.Collapsed;
            documentName.ToolTip=doc.Path??"未保存文档";
            documentType.Text=profile.Name;
            documentType.ToolTip=String.IsNullOrEmpty(profile.Description)?profile.Name:profile.Name+"："+profile.Description;
            if(displayedIcon!=profile.Icon){var icon=new IconView(profile.Icon,16);icon.SetResourceReference(Control.ForegroundProperty,"MutedBrush");documentIcon.Content=icon;displayedIcon=profile.Icon;}
            readViewButton.Content=profile.ReaderLabel??"阅读";
            readViewButton.IsEnabled=profile.CanRead;
            splitViewButton.IsEnabled=profile.CanRead && doc.Kind==DocumentKind.Text;
            wysiwygButton.IsEnabled=profile.CanWysiwyg;
            sourceViewButton.Content=profile.Prose || doc.Kind==DocumentKind.Xlsx?"文本":doc.Kind==DocumentKind.Binary?"十六进制":"源码";
            sourceViewButton.IsEnabled=doc.Kind!=DocumentKind.Image && doc.Kind!=DocumentKind.Pdf && doc.Kind!=DocumentKind.Rtf && doc.Kind!=DocumentKind.Epub;
            System.Windows.Automation.AutomationProperties.SetName(readViewButton,(readViewButton.Content as string)??"阅读");
            System.Windows.Automation.AutomationProperties.SetName(sourceViewButton,(sourceViewButton.Content as string)??"源码");
            systemOpenButton.IsEnabled=doc.Path!=null;
            foreach(var button in new[]{readViewButton,sourceViewButton,splitViewButton,wysiwygButton})
            {
                bool selected=button==readViewButton?Appearance.Layout=="reader":button==splitViewButton?Appearance.Layout=="preview":button==wysiwygButton?Appearance.Layout=="wysiwyg":Appearance.Layout=="single" || Appearance.Layout=="compare";
                button.Tag=selected?"selected":null;
                System.Windows.Automation.AutomationProperties.SetHelpText(button,selected?"当前视图":"切换视图");
            }
        }
        internal void Resize(double width)
        {
            bool stacked=!merged && width<620;
            double rowHeight=merged?Toolbar.BarHeight:stacked?34:40;
            frame.BorderThickness=new Thickness(0,0,0,merged?0:1);
            if(merged)ClearValue(BackgroundProperty);else SetResourceReference(BackgroundProperty,"SurfaceBrush");
            documentBar.Margin=merged?new Thickness(0):stacked?new Thickness(10,4,10,0):new Thickness(12,0,10,0);
            Grid.SetColumnSpan(fileInfo,stacked?2:1);
            Grid.SetRow(viewActions,stacked?1:0);
            Grid.SetColumn(viewActions,stacked?0:1);
            Grid.SetColumnSpan(viewActions,stacked?2:1);
            viewActions.HorizontalAlignment=stacked?HorizontalAlignment.Left:HorizontalAlignment.Right;
            viewActions.Margin=new Thickness(stacked?-6:0,0,0,0);
            fileInfo.MinHeight=stacked?34:rowHeight;
            viewActions.Height=rowHeight;
            documentType.Visibility=width<480?Visibility.Collapsed:Visibility.Visible;
            systemOpenButton.Visibility=width<320?Visibility.Collapsed:Visibility.Visible;
            wysiwygButton.Visibility=width<420?Visibility.Collapsed:Visibility.Visible;
            foreach(var button in new[]{readViewButton,sourceViewButton,splitViewButton,wysiwygButton})
                button.Padding=new Thickness(width<320?8:11,0,width<320?8:11,0);
        }
    }
}
