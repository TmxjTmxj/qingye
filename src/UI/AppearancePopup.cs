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
    internal sealed class AppearancePopup : UserControl
    {
        readonly MainWindow owner;
        Settings Appearance
        {
            get
            {
                return owner.Appearance;
            }
        }
        string preferencesPath
        {
            get
            {
                return owner.PreferencesPath;
            }
        }
        internal Popup Popup
        {
            get;
            private set;
        }
        internal AppearancePopup(MainWindow window)
        {
            owner=window;
            HorizontalContentAlignment=HorizontalAlignment.Stretch;
        }
        internal void Show(Button anchor)
        {
            if(Popup!=null && Popup.IsOpen)
            {
                Popup.IsOpen=false;
                return;
            }
            if(Popup!=null)Popup.Child=null;
            var panel=new StackPanel
            {
                Margin=new Thickness(20,18,20,16)
            };
            var outer=Theme.Popover(new ScrollViewer
            {
                Content=panel,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,MaxHeight=Math.Max(360,SystemParameters.WorkArea.Height-96)
            },344);
            panel.Children.Add(new TextBlock
            {
                Text="外观与布局",FontSize=15,FontWeight=FontWeights.SemiBold,Margin=new Thickness(0,0,0,2)
            });
            panel.Children.Add(SectionLabel("主题"));
            var themes=new UniformGrid
            {
                Columns=4
            };
            var themeCards=new List<KeyValuePair<string,Border>>();
            panel.Children.Add(themes);
            foreach(var pair in new[]
            {
                new[]{"mint","素白"},new[]{"warm","暖纸"},new[]{"lilac","雾紫"},new[]{"dark","夜间"}
            })
            {
                string key=pair[0];
                var colors=Theme.PreviewColors(key);
                var content=new StackPanel
                {
                    Margin=new Thickness(0)
                };
                var card=new Border
                {
                    Child=ThemeSwatch(colors),CornerRadius=new CornerRadius(7),BorderThickness=new Thickness(2),Padding=new Thickness(2),Width=68,HorizontalAlignment=HorizontalAlignment.Center
                };
                MarkCard(card,key==Appearance.Theme);
                content.Children.Add(card);
                var caption=new TextBlock
                {
                    Text=pair[1],FontSize=12,HorizontalAlignment=HorizontalAlignment.Center,Margin=new Thickness(0,6,0,0)
                };
                content.Children.Add(caption);
                themeCards.Add(new KeyValuePair<string,Border>(key,card));
                var button=Theme.Button(null,"",delegate
                {
                    owner.SetTheme(key);
                    foreach(var option in themeCards)MarkCard(option.Value,option.Key==Appearance.Theme);
                });
                button.Content=content;
                button.Padding=new Thickness(0,2,0,4);
                button.Margin=new Thickness(0);
                button.ToolTip=pair[1]+"主题";
                System.Windows.Automation.AutomationProperties.SetName(button,pair[1]+"主题");
                themes.Children.Add(button);
            }
            panel.Children.Add(SectionLabel("强调色"));
            var accents=new StackPanel
            {
                Orientation=Orientation.Horizontal,Margin=new Thickness(-4,0,0,0)
            };
            var accentRings=new List<KeyValuePair<string,Border>>();
            panel.Children.Add(accents);
            foreach(var pair in new[]
            {
                new[]{"","跟随主题"},new[]{"#2B6A55","松绿"},new[]{"#3D5A88","靛蓝"},new[]{"#5A4D96","黛紫"},new[]{"#8A5A2B","赭石"},new[]{"#A23B3B","朱砂"},new[]{"#4A5257","石墨"}
            })
            {
                string color=pair[0];
                var fill=new System.Windows.Shapes.Ellipse();
                if(color=="")fill.SetResourceReference(System.Windows.Shapes.Shape.FillProperty,"AccentBrush");else fill.Fill=Theme.Brush(color);
                if(color=="")
                {
                    var inner=new Grid();inner.Children.Add(fill);
                    var cut=new System.Windows.Shapes.Ellipse{Width=8,Height=8,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};cut.SetResourceReference(System.Windows.Shapes.Shape.FillProperty,"SurfaceBrush");inner.Children.Add(cut);
                    fill=null;
                    var autoRing=new Border{Width=26,Height=26,CornerRadius=new CornerRadius(13),BorderThickness=new Thickness(2),Padding=new Thickness(3),Child=inner};
                    AddAccent(accents,accentRings,autoRing,color,pair[1]);
                    continue;
                }
                var ring=new Border
                {
                    Width=26,Height=26,CornerRadius=new CornerRadius(13),BorderThickness=new Thickness(2),Padding=new Thickness(3),Child=fill
                };
                AddAccent(accents,accentRings,ring,color,pair[1]);
            }
            var custom=Theme.Button("sliders-horizontal","",delegate
            {
                using(var dialog=new System.Windows.Forms.ColorDialog())
                {
                    if(dialog.ShowDialog()==System.Windows.Forms.DialogResult.OK)
                    {
                        Appearance.Accent="#"+dialog.Color.R.ToString("X2")+dialog.Color.G.ToString("X2")+dialog.Color.B.ToString("X2");
                        owner.ApplyAppearance();
                        foreach(var option in accentRings)MarkRing(option.Value,false);
                    }
                }
            });
            custom.ToolTip="自定义强调色";
            custom.Width=32;custom.Height=32;custom.MinHeight=0;
            Theme.Tint(custom,"MutedBrush");
            accents.Children.Add(custom);
            panel.Children.Add(SectionLabel("布局"));
            var layouts=new UniformGrid
            {
                Columns=3
            };
            var layoutFrame=new Border{Child=layouts,CornerRadius=new CornerRadius(7),Padding=new Thickness(3)};
            layoutFrame.SetResourceReference(Border.BackgroundProperty,"PanelBrush");
            panel.Children.Add(layoutFrame);
            var layoutButtons=new List<KeyValuePair<string,Button>>();
            foreach(var pair in new[]
            {
                new[]{"single","一栏","panel-left"},new[]{"compare","对照","columns-2"},new[]{"preview","预览","panel-right"}
            })
            {
                string key=pair[0];
                var content=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Center};
                var icon=Theme.Icon(pair[2],15);
                icon.Margin=new Thickness(0,0,7,0);
                content.Children.Add(icon);
                content.Children.Add(new TextBlock{Text=pair[1],VerticalAlignment=VerticalAlignment.Center});
                Button button=null;
                button=Theme.Button(null,"",delegate
                {
                    owner.SetLayout(key);
                    foreach(var option in layoutButtons)MarkLayout(option.Value,option.Key==Appearance.Layout);
                });
                button.Content=content;
                button.SetResourceReference(FrameworkElement.StyleProperty,"PillButton");
                button.Height=30;button.Margin=new Thickness(0);
                button.ToolTip=pair[1]+"布局";
                MarkLayout(button,Appearance.Layout==key);
                layoutButtons.Add(new KeyValuePair<string,Button>(key,button));
                layouts.Children.Add(button);
            }
            var advanced=new StackPanel
            {
                Margin=new Thickness(0,4,0,0)
            };
            var fontLine=new DockPanel
            {
                Margin=new Thickness(0,2,0,4)
            };
            fontLine.Children.Add(new TextBlock
            {
                Text="字号",VerticalAlignment=VerticalAlignment.Center,Width=44
            });
            var sizeLabel=new TextBlock
            {
                Text=Appearance.FontSize.ToString("0"),Width=26,TextAlignment=TextAlignment.Right,VerticalAlignment=VerticalAlignment.Center
            };
            sizeLabel.SetResourceReference(TextBlock.ForegroundProperty,"MutedBrush");
            DockPanel.SetDock(sizeLabel,Dock.Right);
            fontLine.Children.Add(sizeLabel);
            var slider=new Slider
            {
                Minimum=10,Maximum=40,Value=Appearance.FontSize,TickFrequency=1,IsSnapToTickEnabled=true,VerticalAlignment=VerticalAlignment.Center
            };
            fontLine.Children.Add(slider);
            var fontPreview=new TextBlock
            {
                Text="Aa 中文代码 0123 ()[]",FontSize=Appearance.FontSize,FontFamily=EditorFonts.Compose(Appearance.FontFamily),Margin=new Thickness(0,8,0,8),TextTrimming=TextTrimming.CharacterEllipsis
            };
            fontPreview.SetResourceReference(TextBlock.ForegroundProperty,"TextBrush");
            slider.ValueChanged+=delegate
            {
                Appearance.FontSize=slider.Value;
                sizeLabel.Text=slider.Value.ToString("0");
                fontPreview.FontSize=slider.Value;
                owner.ApplyAppearance();
            };
            advanced.Children.Add(fontLine);
            var zoomHint=Theme.Caption("Ctrl+滚轮、Ctrl+= 与 Ctrl+- 临时缩放，Ctrl+0 重置","FaintBrush",11.5);
            zoomHint.Margin=new Thickness(44,0,0,10);
            advanced.Children.Add(zoomHint);
            var automatic=new CheckBox
            {
                Content="按文件类型设置字体与换行",IsChecked=Appearance.FileAwareDefaults
            };
            advanced.Children.Add(automatic);
            var fontChoices=new List<string>(EditorFonts.Choices);
            if(!String.IsNullOrEmpty(Appearance.FontFamily) && !fontChoices.Contains(Appearance.FontFamily))fontChoices.Insert(0,Appearance.FontFamily);
            var fonts=new ComboBox
            {
                ItemsSource=fontChoices,SelectedItem=Appearance.FontFamily,Margin=new Thickness(25,4,0,0)
            };
            fonts.SelectionChanged+=delegate
            {
                Appearance.FontFamily=(string)fonts.SelectedItem;
                fontPreview.FontFamily=EditorFonts.Compose(Appearance.FontFamily);
                owner.ApplyAppearance();
            };
            advanced.Children.Add(fonts);
            fontPreview.Margin=new Thickness(25,8,0,6);
            advanced.Children.Add(fontPreview);
            var wrap=new CheckBox
            {
                Content="自动换行",IsChecked=Appearance.Wrap
            };
            wrap.Click+=delegate
            {
                Appearance.Wrap=wrap.IsChecked==true;
                owner.ApplyAppearance();
            };
            advanced.Children.Add(wrap);
            var lines=new CheckBox
            {
                Content="显示行号",IsChecked=Appearance.LineNumbers
            };
            lines.Click+=delegate
            {
                Appearance.LineNumbers=lines.IsChecked==true;
                owner.ApplyAppearance();
            };
            advanced.Children.Add(lines);
            fonts.IsEnabled=wrap.IsEnabled=!Appearance.FileAwareDefaults;
            automatic.Click+=delegate
            {
                Appearance.FileAwareDefaults=automatic.IsChecked==true;
                fonts.IsEnabled=wrap.IsEnabled=!Appearance.FileAwareDefaults;
                owner.ApplyAppearance();
            };
            var remember=new CheckBox
            {
                Content="记住外观（不记录文件与工作区）",IsChecked=Appearance.RememberAppearance
            };
            remember.Click+=delegate
            {
                Appearance.RememberAppearance=remember.IsChecked==true;
                if(!Appearance.RememberAppearance)try
                {
                    Appearance.Save(preferencesPath);
                }
                catch(Exception ex)
                {
                    owner.SetNotice(ex.Message);
                }
            };
            advanced.Children.Add(remember);
            var resets=new WrapPanel{Margin=new Thickness(-6,8,0,0)};
            var resetZoom=Theme.Button(null,"重置字号缩放",delegate{owner.ResetTextZoom();});
            var resetLayout=Theme.Button(null,"恢复默认布局",delegate
            {
                Appearance.EditorRatio=.54;
                Appearance.PreviewRatio=.48;
                Appearance.EditorsVertical=true;
                Appearance.PreviewPosition="right";
                owner.SetLayout("single");
                foreach(var option in layoutButtons)MarkLayout(option.Value,option.Key==Appearance.Layout);
            });
            foreach(var reset in new[]{resetZoom,resetLayout}){reset.SetResourceReference(Control.ForegroundProperty,"AccentBrush");reset.Padding=new Thickness(6,4,6,4);reset.MinHeight=0;resets.Children.Add(reset);}
            advanced.Children.Add(resets);
            var divider=Theme.Line();divider.Margin=new Thickness(0,16,0,4);
            panel.Children.Add(divider);
            panel.Children.Add(new Expander
            {
                Header="阅读设置",Content=advanced,Margin=new Thickness(0,0,0,0)
            });
            var divider2=Theme.Line();divider2.Margin=new Thickness(0,4,0,8);
            panel.Children.Add(divider2);
            foreach(var link in new[]{Theme.Button(null,"本地记录与恢复…",()=>{Close();owner.ShowPrivacySettings();}),Theme.Button(null,"命令面板  Ctrl+Shift+P",()=>{Close();owner.ShowCommands();})})
            {
                link.HorizontalAlignment=HorizontalAlignment.Stretch;link.HorizontalContentAlignment=HorizontalAlignment.Left;link.Margin=new Thickness(-8,0,-8,0);link.Padding=new Thickness(8,6,8,6);
                var label=((StackPanel)link.Content);label.HorizontalAlignment=HorizontalAlignment.Left;
                panel.Children.Add(link);
            }
            var help=Theme.Caption("在对照布局中，拖动栏目标题即可调整位置。","FaintBrush",11.5);
            help.Margin=new Thickness(0,8,0,0);
            panel.Children.Add(help);
            Content=outer;
            Popup=new Popup
            {
                Child=this,PlacementTarget=owner,Placement=PlacementMode.Relative,HorizontalOffset=Math.Max(4,owner.ActualWidth-388),VerticalOffset=Toolbar.BarHeight-4,StaysOpen=false,AllowsTransparency=true,PopupAnimation=PopupAnimation.Fade,IsOpen=true
            };
        }
        void AddAccent(StackPanel host,List<KeyValuePair<string,Border>> rings,Border ring,string color,string name)
        {
            bool current=Appearance.Accent==color || String.IsNullOrEmpty(Appearance.Accent) && color=="";
            MarkRing(ring,current);
            rings.Add(new KeyValuePair<string,Border>(color,ring));
            var chip=Theme.Button(null,"",delegate
            {
                Appearance.Accent=color;
                owner.ApplyAppearance();
                foreach(var option in rings)MarkRing(option.Value,option.Key==color);
            });
            chip.Content=ring;
            chip.Width=34;chip.Height=34;chip.MinHeight=0;
            chip.Padding=new Thickness(0);
            chip.ToolTip=name;
            System.Windows.Automation.AutomationProperties.SetName(chip,name);
            host.Children.Add(chip);
        }
        static void MarkRing(Border ring,bool selected){if(selected)ring.SetResourceReference(Border.BorderBrushProperty,"TextBrush");else ring.BorderBrush=Brushes.Transparent;}
        static void MarkCard(Border card,bool selected){if(selected)card.SetResourceReference(Border.BorderBrushProperty,"AccentBrush");else card.BorderBrush=Brushes.Transparent;}
        static void MarkLayout(Button button,bool selected){button.Tag=selected?"selected":null;}
        // A miniature of the window in that theme: frame strip, page with two text lines, accent mark.
        static FrameworkElement ThemeSwatch(string[] colors)
        {
            var page=new Border{Height=42,CornerRadius=new CornerRadius(4),BorderThickness=new Thickness(1),BorderBrush=Theme.Brush(colors[4]),Background=Theme.Brush(colors[1]),ClipToBounds=true};
            var grid=new Grid();grid.RowDefinitions.Add(new RowDefinition{Height=new GridLength(10)});grid.RowDefinitions.Add(new RowDefinition());page.Child=grid;
            var frame=new Border{Background=Theme.Brush(colors[0]),CornerRadius=new CornerRadius(3,3,0,0)};grid.Children.Add(frame);
            var lines=new StackPanel{Margin=new Thickness(7,6,7,0)};Grid.SetRow(lines,1);grid.Children.Add(lines);
            lines.Children.Add(new Border{Height=3,Width=30,HorizontalAlignment=HorizontalAlignment.Left,CornerRadius=new CornerRadius(1.5),Background=Theme.Brush(colors[3]),Margin=new Thickness(0,0,0,4)});
            lines.Children.Add(new Border{Height=3,Width=40,HorizontalAlignment=HorizontalAlignment.Left,CornerRadius=new CornerRadius(1.5),Background=Theme.Brush(colors[3]),Opacity=.35,Margin=new Thickness(0,0,0,4)});
            lines.Children.Add(new Border{Height=3,Width=16,HorizontalAlignment=HorizontalAlignment.Left,CornerRadius=new CornerRadius(1.5),Background=Theme.Brush(colors[2])});
            return page;
        }
        TextBlock SectionLabel(string text)
        {
            var label=new TextBlock
            {
                Text=text,FontSize=12,Margin=new Thickness(0,16,0,8)
            };
            label.SetResourceReference(TextBlock.ForegroundProperty,"MutedBrush");
            return label;
        }
        internal void Close()
        {
            if(Popup!=null)Popup.IsOpen=false;
        }
    }
}
