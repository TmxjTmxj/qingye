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
    // Window title bar: leaf mark, the current document (on wide windows), icon tools
    // and the caption buttons. Tools keep their labels as tooltips and overflow-menu text.
    internal sealed class Toolbar : UserControl
    {
        internal const double BarHeight=44;
        const double MergeWidth=1040;
        readonly MainWindow owner;
        readonly Grid windowHeader;
        readonly StackPanel brand;
        readonly TextBlock brandName;
        readonly ContentControl documentSlot=new ContentControl{VerticalAlignment=VerticalAlignment.Stretch,HorizontalContentAlignment=HorizontalAlignment.Stretch,VerticalContentAlignment=VerticalAlignment.Stretch,Focusable=false,IsTabStop=false};
        Grid documentHome;
        readonly List<Button> windowButtons=new List<Button>();
        internal readonly List<Button> toolButtons=new List<Button>();
        readonly List<Border> separators=new List<Border>();
        internal readonly Button appearanceButton,saveButton,saveDropdown,moreTools,terminalButton;
        internal Toolbar(MainWindow window)
        {
            owner=window;
            HorizontalContentAlignment=HorizontalAlignment.Stretch;
            SetResourceReference(BackgroundProperty,"PanelBrush");
            var header=new Grid{Margin=new Thickness(14,0,0,0)};
            header.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
            header.ColumnDefinitions.Add(new ColumnDefinition());
            header.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
            header.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
            Content=header;
            windowHeader=header;

            brand=new StackPanel{Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(0,0,10,0)};
            var logo=new IconView("leaf",17){Margin=new Thickness(0,0,7,0)};
            logo.SetResourceReference(Control.ForegroundProperty,"AccentBrush");
            brand.Children.Add(logo);
            brandName=new TextBlock{Text="轻页",FontSize=13,FontWeight=FontWeights.SemiBold,VerticalAlignment=VerticalAlignment.Center};
            brand.Children.Add(brandName);
            brand.ToolTip="轻页 · 关闭窗口即清空本次文件列表";
            header.Children.Add(brand);

            Grid.SetColumn(documentSlot,1);
            header.Children.Add(documentSlot);

            var tools=new StackPanel{Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(4,0,6,0)};
            Grid.SetColumn(tools,2);
            header.Children.Add(tools);

            var chrome=new StackPanel{Orientation=Orientation.Horizontal};
            Grid.SetColumn(chrome,3);
            header.Children.Add(chrome);
            foreach(var entry in new[]{new[]{"minus","最小化"},new[]{"square","最大化"},new[]{"x","关闭"}})
            {
                string action=entry[1];
                var control=new Button{Content=new IconView(entry[0],action=="最大化"?12:15),Width=46,Height=BarHeight,Padding=new Thickness(0),Margin=new Thickness(0),ToolTip=action,Focusable=false};
                control.SetResourceReference(FrameworkElement.StyleProperty,action=="关闭"?"WindowCloseButton":"WindowButton");
                System.Windows.Automation.AutomationProperties.SetName(control,action);
                control.Click+=delegate
                {
                    if(action=="最小化")owner.WindowState=WindowState.Minimized;
                    else if(action=="最大化")owner.WindowState=owner.WindowState==WindowState.Maximized?WindowState.Normal:WindowState.Maximized;
                    else owner.Close();
                };
                WindowChrome.SetIsHitTestVisibleInChrome(control,true);
                chrome.Children.Add(control);
                windowButtons.Add(control);
            }

            AddTool(tools,Theme.Button("file-plus","新建",delegate
            {
                owner.NewDocument(true);
            }));
            AddTool(tools,Theme.Button("folder-open","打开",delegate
            {
                var files=Dialogs.PickFiles(owner,false);
                owner.Observe(owner.OpenPathsAsync(files,false));
            }));
            var import=Theme.Button("folder-input","导入",delegate{});
            var importMenu=new ContextMenu();
            importMenu.Items.Add(Theme.Menu("导入更多文件  Ctrl+Shift+O",delegate
            {
                owner.Observe(owner.OpenPathsAsync(Dialogs.PickFiles(owner,true),true));
            }));
            importMenu.Items.Add(Theme.Menu("导入工作区  Ctrl+K",delegate
            {
                var folder=Dialogs.PickFolder(owner);
                if(folder!=null)owner.ImportWorkspace(folder);
            }));
            importMenu.Items.Add(new Separator());
            importMenu.Items.Add(Theme.Menu("清空工作区与本次文件",delegate
            {
                if(owner.CloseDocuments(owner.Session.Documents.ToArray()))
                {
                    owner.ClearWorkspace();
                    owner.NewDocument(true);
                }
            }));
            import.Click+=delegate
            {
                importMenu.PlacementTarget=import.IsVisible?import:moreTools;
                importMenu.Placement=PlacementMode.Bottom;
                importMenu.IsOpen=true;
            };
            AddTool(tools,import);
            AddSeparator(tools);
            saveButton=Theme.Button("save","保存",delegate
            {
                if(owner.Current!=null)owner.SaveDocument(owner.Current,false);
            });
            AddTool(tools,saveButton);
            saveDropdown=Theme.Button("chevron-down","",delegate{});
            saveDropdown.ToolTip="另存、导出与打印";
            System.Windows.Automation.AutomationProperties.SetName(saveDropdown,"另存、导出与打印");
            saveDropdown.Width=18;saveDropdown.Height=30;saveDropdown.MinHeight=0;saveDropdown.Padding=new Thickness(0);saveDropdown.Margin=new Thickness(-2,0,0,0);
            ShrinkIcon(saveDropdown,12);Theme.Tint(saveDropdown,"MutedBrush");
            WindowChrome.SetIsHitTestVisibleInChrome(saveDropdown,true);
            tools.Children.Add(saveDropdown);
            AddSeparator(tools);
            var saveMenu=new ContextMenu();
            saveMenu.Items.Add(Theme.Menu("另存为  Ctrl+Shift+S",delegate
            {
                if(owner.Current!=null)owner.SaveDocument(owner.Current,true);
            }));
            saveMenu.Items.Add(Theme.Menu("导出为其他格式…",delegate
            {
                if(owner.Current!=null)owner.Exports.Export(owner.Current);
            }));
            saveMenu.Items.Add(Theme.Menu("打印当前阅读内容  Ctrl+Alt+P",delegate
            {
                owner.PrintCurrent();
            }));
            saveMenu.Items.Add(new Separator());
            saveMenu.Items.Add(Theme.Menu("保存所有修改",delegate
            {
                foreach(var doc in owner.Session.Documents.Where(d=>d.IsDirty).ToArray())if(!owner.SaveDocument(doc,false))break;
            }));
            saveButton.ContextMenu=saveMenu;
            saveDropdown.Click+=delegate{saveMenu.PlacementTarget=saveDropdown;saveMenu.Placement=PlacementMode.Bottom;saveMenu.IsOpen=true;};
            AddTool(tools,Theme.Button("search","搜索",owner.ToggleSearch));
            toolButtons.Last().ToolTip="搜索";
            appearanceButton=Theme.Button("sliders-horizontal","外观与布局",delegate{});
            appearanceButton.Click+=delegate
            {
                owner.ShowAppearance(appearanceButton);
            };
            AddTool(tools,appearanceButton);
            AddSeparator(tools);
            terminalButton=Theme.Button("terminal","终端",owner.ToggleTerminal);
            terminalButton.ToolTip="CMD  Ctrl+`";
            System.Windows.Automation.AutomationProperties.SetName(terminalButton,"终端");
            AddTool(tools,terminalButton);
            var newMenu=new ContextMenu();newMenu.Items.Add(Theme.Menu("新建文件  Ctrl+N",()=>owner.NewDocument(true)));newMenu.Items.Add(Theme.Menu("新建独立窗口  Ctrl+Shift+N",owner.NewWindow));toolButtons[0].ContextMenu=newMenu;
            toolButtons[0].ToolTip="新建  Ctrl+N";import.ToolTip="导入";
            AddTool(tools,Theme.Button("command","命令",owner.ShowCommands));toolButtons.Last().ToolTip="命令面板  Ctrl+Shift+P";
            owner.RegisterName("AppearanceButton",appearanceButton);
            moreTools=Theme.Button("ellipsis","",delegate{});
            moreTools.ToolTip="更多工具";
            System.Windows.Automation.AutomationProperties.SetName(moreTools,"更多工具");
            moreTools.Width=32;moreTools.Height=30;moreTools.MinHeight=0;
            moreTools.Visibility=Visibility.Collapsed;
            WindowChrome.SetIsHitTestVisibleInChrome(moreTools,true);
            tools.Children.Add(moreTools);
            owner.RegisterName("MoreToolsButton",moreTools);
            moreTools.Click+=delegate
            {
                var menu=new ContextMenu();
                foreach(var tool in toolButtons.Where(b=>b.Visibility==Visibility.Collapsed && !((b.ToolTip as string)??"").StartsWith("命令面板",StringComparison.Ordinal)))
                {
                    var button=tool;
                    var item=Theme.Menu(button.ToolTip as string,delegate
                    {
                        if(button==appearanceButton)owner.ShowAppearance(moreTools);
                        else button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    });
                    item.IsEnabled=button.IsEnabled;
                    menu.Items.Add(item);
                }
                menu.Items.Add(new Separator());menu.Items.Add(Theme.Menu("命令面板  Ctrl+Shift+P",owner.ShowCommands));menu.Items.Add(Theme.Menu("另存、导出与打印",()=>{saveMenu.PlacementTarget=moreTools;saveMenu.IsOpen=true;}));
                moreTools.ContextMenu=menu;
                menu.PlacementTarget=moreTools;
                menu.Placement=PlacementMode.Bottom;
                menu.IsOpen=true;
            };
        }
        static void ShrinkIcon(Button button,double size){var content=button.Content as StackPanel;if(content==null)return;foreach(var icon in content.Children.OfType<IconView>()){icon.Width=size;icon.Height=size;}}
        void AddTool(StackPanel tools,Button button)
        {
            WindowChrome.SetIsHitTestVisibleInChrome(button,true);
            Theme.Compact(button,true);
            button.Width=32;button.Height=30;button.MinHeight=0;
            button.Margin=new Thickness(1,0,1,0);
            toolButtons.Add(button);
            tools.Children.Add(button);
        }
        void AddSeparator(StackPanel tools)
        {
            var line=new Border{Width=1,Height=16,Margin=new Thickness(6,0,6,0),VerticalAlignment=VerticalAlignment.Center};
            line.SetResourceReference(Border.BackgroundProperty,"LineBrush");
            separators.Add(line);
            tools.Children.Add(line);
        }
        // Wide windows carry the document name and view tabs inside the title bar;
        // narrower ones return the document bar to its own row below.
        void PlaceDocumentBar(bool merged)
        {
            var bar=owner.documentBar;
            if(bar==null)return;
            if(documentHome==null)documentHome=bar.Parent as Grid;
            if(merged==bar.Merged && (merged?bar.Parent==documentSlot:bar.Parent!=documentSlot))return;
            if(merged)
            {
                var parent=bar.Parent as Panel;if(parent!=null)parent.Children.Remove(bar);
                documentSlot.Content=bar;
            }
            else if(documentHome!=null)
            {
                documentSlot.Content=null;
                if(bar.Parent==null){Grid.SetRow(bar,2);documentHome.Children.Add(bar);}
            }
            bar.Merged=merged;
        }
        internal void Resize(double width)
        {
            bool narrow=width<720,tiny=width<420;
            PlaceDocumentBar(width>=MergeWidth);
            foreach(var button in toolButtons)
            {
                bool keep=!narrow || button==toolButtons[1] && width>=260 || button==saveButton && !tiny;
                button.Visibility=keep?Visibility.Visible:Visibility.Collapsed;
            }
            saveDropdown.Visibility=saveButton.Visibility;
            moreTools.Visibility=narrow?Visibility.Visible:Visibility.Collapsed;
            foreach(var line in separators)line.Visibility=narrow?Visibility.Collapsed:Visibility.Visible;
            brandName.Visibility=tiny?Visibility.Collapsed:Visibility.Visible;
            brand.Visibility=width<260?Visibility.Collapsed:Visibility.Visible;
            windowHeader.Margin=new Thickness(narrow?10:14,0,0,0);
            foreach(var button in windowButtons)
            {
                button.Width=narrow?38:46;
                button.Visibility=width<300 && button!=windowButtons.Last()?Visibility.Collapsed:Visibility.Visible;
            }
        }
    }
}
