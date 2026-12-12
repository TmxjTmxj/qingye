using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Markup;
using System.Windows.Automation;
using Qingye.Core;
namespace Qingye.UI
{
    // Visual system for the whole window: palette tokens, control templates and
    // small factories. Presentation only; no document or file behaviour lives here.
    public static class Theme
    {
        public static readonly FontFamily UiFont=new FontFamily("Segoe UI, Microsoft YaHei UI");
        public static readonly FontFamily ReadingFont=new FontFamily("Segoe UI, Microsoft YaHei UI");
        public static readonly FontFamily CodeFont=new FontFamily("Cascadia Mono, Consolas, Microsoft YaHei UI");
        // WPF lays out long FlowDocument runs far more cheaply in Consolas than in the
        // Cascadia families. Short snippets keep the preferred face; long code falls
        // back so a large preview does not allocate an extra megabyte on every edit.
        public static readonly FontFamily ReadingCodeFont=new FontFamily("Consolas, Microsoft YaHei UI");
        public static FontFamily FlowCodeFont(int length){return length>8192?ReadingCodeFont:CodeFont;}
        public static Brush Brush(string hex){var brush=new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));brush.Freeze();return brush;}
        static Color ColorOf(string hex){return (Color)ColorConverter.ConvertFromString(hex);}
        static string Hex(Color c){return "#"+c.R.ToString("X2")+c.G.ToString("X2")+c.B.ToString("X2");}
        // Linear blend of two opaque colours; t=0 keeps the first.
        internal static string Mix(string first,string second,double t)
        {
            Color a=ColorOf(first),b=ColorOf(second);
            return Hex(Color.FromRgb((byte)Math.Round(a.R+(b.R-a.R)*t),(byte)Math.Round(a.G+(b.G-a.G)*t),(byte)Math.Round(a.B+(b.B-a.B)*t)));
        }
        static double Luminance(string hex){Color c=ColorOf(hex);Func<double,double> f=v=>{v/=255;return v<=0.03928?v/12.92:Math.Pow((v+0.055)/1.055,2.4);};return 0.2126*f(c.R)+0.7152*f(c.G)+0.0722*f(c.B);}

        const string Shadow="<DropShadowEffect BlurRadius='22' ShadowDepth='6' Direction='270' Opacity='0.16' Color='#101814'/>";
        const string ButtonStyles=@"
<Style TargetType='Button'>
 <Setter Property='FontSize' Value='13'/><Setter Property='Padding' Value='10,6'/><Setter Property='Margin' Value='0'/>
 <Setter Property='Background' Value='Transparent'/><Setter Property='Foreground' Value='{DynamicResource TextBrush}'/>
 <Setter Property='BorderBrush' Value='Transparent'/><Setter Property='BorderThickness' Value='0'/><Setter Property='Cursor' Value='Hand'/>
 <Setter Property='FocusVisualStyle' Value='{x:Null}'/><Setter Property='SnapsToDevicePixels' Value='True'/>
 <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='Button'>
  <Grid>
   <Border x:Name='root' Background='{TemplateBinding Background}' BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='{TemplateBinding BorderThickness}' CornerRadius='6'/>
   <Border x:Name='tint' Background='{DynamicResource HoverBrush}' CornerRadius='6' Opacity='0'/>
   <Border x:Name='focus' BorderBrush='{DynamicResource AccentBrush}' BorderThickness='1.5' CornerRadius='6' Opacity='0'/>
   <ContentPresenter Margin='{TemplateBinding Padding}' VerticalAlignment='Center' HorizontalAlignment='Center' RecognizesAccessKey='True'/>
  </Grid>
  <ControlTemplate.Triggers>
   <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='tint' Property='Opacity' Value='1'/></Trigger>
   <Trigger Property='IsPressed' Value='True'><Setter TargetName='tint' Property='Background' Value='{DynamicResource PressedBrush}'/></Trigger>
   <Trigger Property='IsKeyboardFocused' Value='True'><Setter TargetName='focus' Property='Opacity' Value='1'/></Trigger>
   <Trigger Property='IsEnabled' Value='False'><Setter Property='Opacity' Value='0.38'/></Trigger>
  </ControlTemplate.Triggers>
 </ControlTemplate></Setter.Value></Setter>
</Style>
<Style x:Key='PrimaryButton' TargetType='Button' BasedOn='{StaticResource {x:Type Button}}'>
 <Setter Property='Background' Value='{DynamicResource AccentBrush}'/><Setter Property='Foreground' Value='{DynamicResource OnAccentBrush}'/>
 <Setter Property='Padding' Value='16,7'/><Setter Property='FontWeight' Value='SemiBold'/>
 <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='Button'>
  <Grid>
   <Border x:Name='root' Background='{TemplateBinding Background}' CornerRadius='6'/>
   <Border x:Name='tint' Background='#FFFFFF' CornerRadius='6' Opacity='0'/>
   <Border x:Name='focus' BorderBrush='{DynamicResource TextBrush}' BorderThickness='1.5' CornerRadius='6' Opacity='0'/>
   <ContentPresenter Margin='{TemplateBinding Padding}' VerticalAlignment='Center' HorizontalAlignment='Center' RecognizesAccessKey='True'/>
  </Grid>
  <ControlTemplate.Triggers>
   <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='tint' Property='Opacity' Value='0.1'/></Trigger>
   <Trigger Property='IsPressed' Value='True'><Setter TargetName='tint' Property='Background' Value='#000000'/><Setter TargetName='tint' Property='Opacity' Value='0.12'/></Trigger>
   <Trigger Property='IsKeyboardFocused' Value='True'><Setter TargetName='focus' Property='Opacity' Value='1'/></Trigger>
   <Trigger Property='IsEnabled' Value='False'><Setter Property='Opacity' Value='0.38'/></Trigger>
  </ControlTemplate.Triggers>
 </ControlTemplate></Setter.Value></Setter>
</Style>
<Style x:Key='SecondaryButton' TargetType='Button' BasedOn='{StaticResource {x:Type Button}}'>
 <Setter Property='Background' Value='{DynamicResource SurfaceBrush}'/><Setter Property='BorderBrush' Value='{DynamicResource ControlLineBrush}'/>
 <Setter Property='BorderThickness' Value='1'/><Setter Property='Padding' Value='14,6'/>
</Style>
<Style x:Key='TabButton' TargetType='Button' BasedOn='{StaticResource {x:Type Button}}'>
 <Setter Property='Foreground' Value='{DynamicResource MutedBrush}'/><Setter Property='Padding' Value='11,0'/>
 <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='Button'>
  <Grid Background='Transparent'>
   <Border x:Name='focus' BorderBrush='{DynamicResource AccentBrush}' BorderThickness='1.5' CornerRadius='5' Margin='2,7' Opacity='0'/>
   <ContentPresenter x:Name='label' Margin='{TemplateBinding Padding}' VerticalAlignment='Center' HorizontalAlignment='Center'/>
   <Border x:Name='bar' Height='2' VerticalAlignment='Bottom' Margin='11,0' CornerRadius='1' Background='{DynamicResource AccentBrush}' Opacity='0'/>
  </Grid>
  <ControlTemplate.Triggers>
   <Trigger Property='IsMouseOver' Value='True'><Setter Property='Foreground' Value='{DynamicResource TextBrush}'/></Trigger>
   <Trigger Property='Tag' Value='selected'><Setter TargetName='bar' Property='Opacity' Value='1'/><Setter Property='Foreground' Value='{DynamicResource TextBrush}'/><Setter Property='FontWeight' Value='SemiBold'/></Trigger>
   <Trigger Property='IsKeyboardFocused' Value='True'><Setter TargetName='focus' Property='Opacity' Value='1'/></Trigger>
   <Trigger Property='IsEnabled' Value='False'><Setter Property='Opacity' Value='0.38'/></Trigger>
  </ControlTemplate.Triggers>
 </ControlTemplate></Setter.Value></Setter>
</Style>
<Style x:Key='PillButton' TargetType='Button' BasedOn='{StaticResource {x:Type Button}}'>
 <Setter Property='Foreground' Value='{DynamicResource MutedBrush}'/><Setter Property='Padding' Value='9,4'/><Setter Property='FontSize' Value='12.5'/>
 <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='Button'>
  <Grid>
   <Border x:Name='root' Background='Transparent' CornerRadius='5'/>
   <Border x:Name='focus' BorderBrush='{DynamicResource AccentBrush}' BorderThickness='1.5' CornerRadius='5' Opacity='0'/>
   <ContentPresenter Margin='{TemplateBinding Padding}' VerticalAlignment='Center' HorizontalAlignment='Center'/>
  </Grid>
  <ControlTemplate.Triggers>
   <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='root' Property='Background' Value='{DynamicResource HoverBrush}'/><Setter Property='Foreground' Value='{DynamicResource TextBrush}'/></Trigger>
   <Trigger Property='Tag' Value='selected'><Setter TargetName='root' Property='Background' Value='{DynamicResource HoverBrush}'/><Setter Property='Foreground' Value='{DynamicResource TextBrush}'/><Setter Property='FontWeight' Value='SemiBold'/></Trigger>
   <Trigger Property='IsKeyboardFocused' Value='True'><Setter TargetName='focus' Property='Opacity' Value='1'/></Trigger>
   <Trigger Property='IsEnabled' Value='False'><Setter Property='Opacity' Value='0.38'/></Trigger>
  </ControlTemplate.Triggers>
 </ControlTemplate></Setter.Value></Setter>
</Style>
<Style x:Key='StatusButton' TargetType='Button' BasedOn='{StaticResource {x:Type Button}}'>
 <Setter Property='Foreground' Value='{DynamicResource MutedBrush}'/><Setter Property='Padding' Value='7,2'/><Setter Property='FontSize' Value='12'/>
 <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='Button'>
  <Grid>
   <Border x:Name='root' Background='Transparent' CornerRadius='4'/>
   <Border x:Name='focus' BorderBrush='{DynamicResource AccentBrush}' BorderThickness='1.5' CornerRadius='4' Opacity='0'/>
   <ContentPresenter Margin='{TemplateBinding Padding}' VerticalAlignment='Center' HorizontalAlignment='Center'/>
  </Grid>
  <ControlTemplate.Triggers>
   <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='root' Property='Background' Value='{DynamicResource HoverBrush}'/><Setter Property='Foreground' Value='{DynamicResource TextBrush}'/></Trigger>
   <Trigger Property='IsKeyboardFocused' Value='True'><Setter TargetName='focus' Property='Opacity' Value='1'/></Trigger>
   <Trigger Property='IsEnabled' Value='False'><Setter Property='Opacity' Value='0.5'/></Trigger>
  </ControlTemplate.Triggers>
 </ControlTemplate></Setter.Value></Setter>
</Style>
<Style x:Key='WindowButton' TargetType='Button'>
 <Setter Property='Background' Value='Transparent'/><Setter Property='Foreground' Value='{DynamicResource TextBrush}'/><Setter Property='FocusVisualStyle' Value='{x:Null}'/>
 <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='Button'>
  <Border x:Name='root' Background='{TemplateBinding Background}'><ContentPresenter VerticalAlignment='Center' HorizontalAlignment='Center'/></Border>
  <ControlTemplate.Triggers>
   <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='root' Property='Background' Value='{DynamicResource HoverBrush}'/></Trigger>
   <Trigger Property='IsPressed' Value='True'><Setter TargetName='root' Property='Background' Value='{DynamicResource PressedBrush}'/></Trigger>
  </ControlTemplate.Triggers>
 </ControlTemplate></Setter.Value></Setter>
</Style>
<Style x:Key='WindowCloseButton' TargetType='Button' BasedOn='{StaticResource WindowButton}'>
 <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='Button'>
  <Border x:Name='root' Background='{TemplateBinding Background}'><ContentPresenter VerticalAlignment='Center' HorizontalAlignment='Center'/></Border>
  <ControlTemplate.Triggers>
   <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='root' Property='Background' Value='#C42B1C'/><Setter Property='Foreground' Value='#FFFFFF'/></Trigger>
   <Trigger Property='IsPressed' Value='True'><Setter TargetName='root' Property='Background' Value='#A32418'/><Setter Property='Foreground' Value='#FFFFFF'/></Trigger>
  </ControlTemplate.Triggers>
 </ControlTemplate></Setter.Value></Setter>
</Style>";

        const string InputStyles=@"
<Style TargetType='TextBox'>
 <Setter Property='FontSize' Value='13'/><Setter Property='Padding' Value='8,5'/><Setter Property='MinHeight' Value='30'/>
 <Setter Property='BorderBrush' Value='{DynamicResource ControlLineBrush}'/><Setter Property='BorderThickness' Value='1'/>
 <Setter Property='Background' Value='{DynamicResource SurfaceBrush}'/><Setter Property='Foreground' Value='{DynamicResource TextBrush}'/>
 <Setter Property='CaretBrush' Value='{DynamicResource TextBrush}'/><Setter Property='SelectionBrush' Value='{DynamicResource AccentBrush}'/>
 <Setter Property='FocusVisualStyle' Value='{x:Null}'/><Setter Property='VerticalContentAlignment' Value='Center'/>
 <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='TextBox'>
  <Border x:Name='root' Background='{TemplateBinding Background}' BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='{TemplateBinding BorderThickness}' CornerRadius='6' SnapsToDevicePixels='True'>
   <Grid>
    <TextBlock x:Name='hint' Text='{Binding Tag, RelativeSource={RelativeSource TemplatedParent}}' Foreground='{DynamicResource FaintBrush}' Margin='{TemplateBinding Padding}' Padding='2,0,0,0' VerticalAlignment='{TemplateBinding VerticalContentAlignment}' IsHitTestVisible='False' Visibility='Collapsed' TextTrimming='CharacterEllipsis'/>
    <ScrollViewer x:Name='PART_ContentHost' Focusable='False' VerticalAlignment='{TemplateBinding VerticalContentAlignment}'/>
   </Grid>
  </Border>
  <ControlTemplate.Triggers>
   <Trigger Property='Text' Value=''><Setter TargetName='hint' Property='Visibility' Value='Visible'/></Trigger>
   <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='root' Property='BorderBrush' Value='{DynamicResource FaintBrush}'/></Trigger>
   <Trigger Property='IsKeyboardFocusWithin' Value='True'><Setter TargetName='root' Property='BorderBrush' Value='{DynamicResource AccentBrush}'/></Trigger>
   <Trigger Property='IsEnabled' Value='False'><Setter Property='Opacity' Value='0.45'/></Trigger>
  </ControlTemplate.Triggers>
 </ControlTemplate></Setter.Value></Setter>
</Style>
<Style TargetType='ComboBox'>
 <Setter Property='FontSize' Value='13'/><Setter Property='Padding' Value='7,4'/><Setter Property='MinHeight' Value='30'/><Setter Property='MinWidth' Value='90'/>
 <Setter Property='BorderBrush' Value='{DynamicResource ControlLineBrush}'/><Setter Property='BorderThickness' Value='1'/>
 <Setter Property='Background' Value='{DynamicResource SurfaceBrush}'/><Setter Property='Foreground' Value='{DynamicResource TextBrush}'/><Setter Property='FocusVisualStyle' Value='{x:Null}'/>
 <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='ComboBox'>
  <Grid>
   <Border x:Name='root' Background='{TemplateBinding Background}' BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='{TemplateBinding BorderThickness}' CornerRadius='6'>
    <Grid>
     <ContentPresenter x:Name='ContentSite' IsHitTestVisible='False' Margin='9,0,26,0' VerticalAlignment='Center' HorizontalAlignment='Left' Content='{TemplateBinding SelectionBoxItem}' ContentTemplate='{TemplateBinding SelectionBoxItemTemplate}' ContentStringFormat='{TemplateBinding SelectionBoxItemStringFormat}'/>
     <Path Data='M 0 0 L 4 4 L 8 0' Stroke='{DynamicResource MutedBrush}' StrokeThickness='1.4' StrokeStartLineCap='Round' StrokeEndLineCap='Round' HorizontalAlignment='Right' VerticalAlignment='Center' Margin='0,1,10,0'/>
     <ToggleButton x:Name='toggle' Focusable='False' ClickMode='Press' IsChecked='{Binding IsDropDownOpen, Mode=TwoWay, RelativeSource={RelativeSource TemplatedParent}}'><ToggleButton.Template><ControlTemplate TargetType='ToggleButton'><Border Background='Transparent'/></ControlTemplate></ToggleButton.Template></ToggleButton>
    </Grid>
   </Border>
   <Popup x:Name='PART_Popup' AllowsTransparency='True' Focusable='False' IsOpen='{TemplateBinding IsDropDownOpen}' Placement='Bottom' PopupAnimation='Fade' StaysOpen='False'>
    <Border Margin='0,4,10,12' Background='{DynamicResource SurfaceBrush}' BorderBrush='{DynamicResource LineBrush}' BorderThickness='1' CornerRadius='8' Padding='4' MinWidth='{TemplateBinding ActualWidth}' MaxHeight='{TemplateBinding MaxDropDownHeight}'>
     <Border.Effect>"+Shadow+@"</Border.Effect>
     <ScrollViewer SnapsToDevicePixels='True'><ItemsPresenter/></ScrollViewer>
    </Border>
   </Popup>
  </Grid>
  <ControlTemplate.Triggers>
   <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='root' Property='BorderBrush' Value='{DynamicResource FaintBrush}'/></Trigger>
   <Trigger Property='IsKeyboardFocusWithin' Value='True'><Setter TargetName='root' Property='BorderBrush' Value='{DynamicResource AccentBrush}'/></Trigger>
   <Trigger Property='IsEnabled' Value='False'><Setter Property='Opacity' Value='0.4'/></Trigger>
  </ControlTemplate.Triggers>
 </ControlTemplate></Setter.Value></Setter>
</Style>
<Style TargetType='ComboBoxItem'>
 <Setter Property='Padding' Value='9,6'/><Setter Property='Foreground' Value='{DynamicResource TextBrush}'/>
 <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='ComboBoxItem'>
  <Border x:Name='root' Background='Transparent' CornerRadius='5' Padding='{TemplateBinding Padding}' SnapsToDevicePixels='True'><ContentPresenter/></Border>
  <ControlTemplate.Triggers>
   <Trigger Property='IsHighlighted' Value='True'><Setter TargetName='root' Property='Background' Value='{DynamicResource HoverBrush}'/></Trigger>
   <Trigger Property='IsSelected' Value='True'><Setter TargetName='root' Property='Background' Value='{DynamicResource AccentSoftBrush}'/><Setter Property='Foreground' Value='{DynamicResource AccentBrush}'/></Trigger>
  </ControlTemplate.Triggers>
 </ControlTemplate></Setter.Value></Setter>
</Style>
<Style TargetType='CheckBox'>
 <Setter Property='FontSize' Value='13'/><Setter Property='Margin' Value='0,5'/><Setter Property='Foreground' Value='{DynamicResource TextBrush}'/>
 <Setter Property='Cursor' Value='Hand'/><Setter Property='FocusVisualStyle' Value='{x:Null}'/><Setter Property='Background' Value='Transparent'/>
 <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='CheckBox'>
  <Grid Background='Transparent'>
   <Grid.ColumnDefinitions><ColumnDefinition Width='Auto'/><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>
   <Border x:Name='box' Width='16' Height='16' CornerRadius='4' BorderThickness='1.25' BorderBrush='{DynamicResource FaintBrush}' Background='{DynamicResource SurfaceBrush}' VerticalAlignment='Top' Margin='0,2,0,0'>
    <Path x:Name='mark' Data='M 3.2 8.2 L 6.4 11.2 L 12.6 4.8' Stroke='{DynamicResource OnAccentBrush}' StrokeThickness='1.8' StrokeStartLineCap='Round' StrokeEndLineCap='Round' StrokeLineJoin='Round' Visibility='Collapsed' Margin='-1.25'/>
   </Border>
   <ContentPresenter Grid.Column='1' Margin='9,0,0,0' VerticalAlignment='Center' RecognizesAccessKey='True'/>
  </Grid>
  <ControlTemplate.Triggers>
   <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='box' Property='BorderBrush' Value='{DynamicResource AccentBrush}'/></Trigger>
   <Trigger Property='IsKeyboardFocused' Value='True'><Setter TargetName='box' Property='BorderBrush' Value='{DynamicResource AccentBrush}'/><Setter TargetName='box' Property='BorderThickness' Value='2'/></Trigger>
   <Trigger Property='IsChecked' Value='True'><Setter TargetName='box' Property='Background' Value='{DynamicResource AccentBrush}'/><Setter TargetName='box' Property='BorderBrush' Value='{DynamicResource AccentBrush}'/><Setter TargetName='mark' Property='Visibility' Value='Visible'/></Trigger>
   <Trigger Property='IsEnabled' Value='False'><Setter Property='Opacity' Value='0.42'/></Trigger>
  </ControlTemplate.Triggers>
 </ControlTemplate></Setter.Value></Setter>
</Style>
<Style TargetType='Slider'>
 <Setter Property='FocusVisualStyle' Value='{x:Null}'/><Setter Property='Height' Value='22'/>
 <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='Slider'>
  <Grid VerticalAlignment='Center'>
   <Border Height='4' CornerRadius='2' Background='{DynamicResource LineBrush}' VerticalAlignment='Center' Margin='7,0'/>
   <Track x:Name='PART_Track'>
    <Track.DecreaseRepeatButton><RepeatButton Command='Slider.DecreaseLarge' Focusable='False'><RepeatButton.Template><ControlTemplate TargetType='RepeatButton'><Grid Background='Transparent'><Border Height='4' CornerRadius='2' Background='{DynamicResource AccentBrush}' Margin='7,0,0,0'/></Grid></ControlTemplate></RepeatButton.Template></RepeatButton></Track.DecreaseRepeatButton>
    <Track.IncreaseRepeatButton><RepeatButton Command='Slider.IncreaseLarge' Focusable='False'><RepeatButton.Template><ControlTemplate TargetType='RepeatButton'><Border Background='Transparent'/></ControlTemplate></RepeatButton.Template></RepeatButton></Track.IncreaseRepeatButton>
    <Track.Thumb><Thumb><Thumb.Template><ControlTemplate TargetType='Thumb'><Ellipse x:Name='knob' Width='14' Height='14' Fill='{DynamicResource SurfaceBrush}' Stroke='{DynamicResource AccentBrush}' StrokeThickness='2'/></ControlTemplate></Thumb.Template></Thumb></Track.Thumb>
   </Track>
  </Grid>
 </ControlTemplate></Setter.Value></Setter>
</Style>";

        const string ListStyles=@"
<Style TargetType='ListBoxItem'>
 <Setter Property='Foreground' Value='{DynamicResource TextBrush}'/><Setter Property='HorizontalContentAlignment' Value='Stretch'/><Setter Property='FocusVisualStyle' Value='{x:Null}'/>
 <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='ListBoxItem'>
  <Border x:Name='item' Background='Transparent' CornerRadius='5' Padding='{TemplateBinding Padding}' Margin='4,1'><ContentPresenter/></Border>
  <ControlTemplate.Triggers>
   <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='item' Property='Background' Value='{DynamicResource HoverBrush}'/></Trigger>
   <Trigger Property='IsSelected' Value='True'><Setter TargetName='item' Property='Background' Value='{DynamicResource AccentSoftBrush}'/></Trigger>
  </ControlTemplate.Triggers>
 </ControlTemplate></Setter.Value></Setter>
</Style>
<Style TargetType='TreeViewItem'>
 <Setter Property='Foreground' Value='{DynamicResource TextBrush}'/><Setter Property='Padding' Value='4,4'/><Setter Property='FocusVisualStyle' Value='{x:Null}'/>
 <Setter Property='HorizontalContentAlignment' Value='Left'/>
 <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='TreeViewItem'>
  <StackPanel>
   <Border x:Name='bd' Background='Transparent' CornerRadius='5' Padding='{TemplateBinding Padding}' SnapsToDevicePixels='True'>
    <DockPanel>
     <ToggleButton x:Name='expander' DockPanel.Dock='Left' Width='16' Height='16' Margin='0,0,4,0' Focusable='False' ClickMode='Press' IsChecked='{Binding IsExpanded, Mode=TwoWay, RelativeSource={RelativeSource TemplatedParent}}'>
      <ToggleButton.Template><ControlTemplate TargetType='ToggleButton'>
       <Border Background='Transparent'><Path x:Name='chevron' Data='M 0 0 L 3.5 3.5 L 0 7' Stroke='{DynamicResource MutedBrush}' StrokeThickness='1.4' StrokeStartLineCap='Round' StrokeEndLineCap='Round' HorizontalAlignment='Center' VerticalAlignment='Center' RenderTransformOrigin='0.5,0.5'/></Border>
       <ControlTemplate.Triggers><Trigger Property='IsChecked' Value='True'><Setter TargetName='chevron' Property='RenderTransform'><Setter.Value><RotateTransform Angle='90'/></Setter.Value></Setter></Trigger></ControlTemplate.Triggers>
      </ControlTemplate></ToggleButton.Template>
     </ToggleButton>
     <ContentPresenter x:Name='PART_Header' ContentSource='Header' VerticalAlignment='Center' HorizontalAlignment='{TemplateBinding HorizontalContentAlignment}'/>
    </DockPanel>
   </Border>
   <ItemsPresenter x:Name='ItemsHost' Margin='12,0,0,0' Visibility='Collapsed'/>
  </StackPanel>
  <ControlTemplate.Triggers>
   <Trigger Property='IsExpanded' Value='True'><Setter TargetName='ItemsHost' Property='Visibility' Value='Visible'/></Trigger>
   <Trigger Property='HasItems' Value='False'><Setter TargetName='expander' Property='Visibility' Value='Hidden'/></Trigger>
   <Trigger SourceName='bd' Property='IsMouseOver' Value='True'><Setter TargetName='bd' Property='Background' Value='{DynamicResource HoverBrush}'/></Trigger>
   <Trigger Property='IsSelected' Value='True'><Setter TargetName='bd' Property='Background' Value='{DynamicResource AccentSoftBrush}'/></Trigger>
   <Trigger Property='IsEnabled' Value='False'><Setter Property='Foreground' Value='{DynamicResource MutedBrush}'/></Trigger>
  </ControlTemplate.Triggers>
 </ControlTemplate></Setter.Value></Setter>
</Style>
<Style TargetType='ScrollBar'>
 <Setter Property='Width' Value='10'/><Setter Property='MinWidth' Value='10'/><Setter Property='Background' Value='Transparent'/>
 <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='ScrollBar'>
  <Grid Background='{TemplateBinding Background}'>
   <Track x:Name='PART_Track' IsDirectionReversed='True'>
    <Track.DecreaseRepeatButton><RepeatButton x:Name='decrease' Command='ScrollBar.PageUpCommand' Focusable='False'><RepeatButton.Template><ControlTemplate TargetType='RepeatButton'><Border Background='Transparent'/></ControlTemplate></RepeatButton.Template></RepeatButton></Track.DecreaseRepeatButton>
    <Track.Thumb><Thumb><Thumb.Template><ControlTemplate TargetType='Thumb'><Border x:Name='thumb' Background='{DynamicResource MutedBrush}' Opacity='0.28' Margin='2.5' CornerRadius='2.5'/><ControlTemplate.Triggers><Trigger Property='IsMouseOver' Value='True'><Setter TargetName='thumb' Property='Opacity' Value='0.5'/><Setter TargetName='thumb' Property='Margin' Value='1.5'/></Trigger><Trigger Property='IsDragging' Value='True'><Setter TargetName='thumb' Property='Opacity' Value='0.62'/><Setter TargetName='thumb' Property='Margin' Value='1.5'/></Trigger></ControlTemplate.Triggers></ControlTemplate></Thumb.Template></Thumb></Track.Thumb>
    <Track.IncreaseRepeatButton><RepeatButton x:Name='increase' Command='ScrollBar.PageDownCommand' Focusable='False'><RepeatButton.Template><ControlTemplate TargetType='RepeatButton'><Border Background='Transparent'/></ControlTemplate></RepeatButton.Template></RepeatButton></Track.IncreaseRepeatButton>
   </Track>
  </Grid>
  <ControlTemplate.Triggers>
   <Trigger Property='Orientation' Value='Horizontal'>
    <Setter Property='Width' Value='Auto'/><Setter Property='MinWidth' Value='0'/><Setter Property='Height' Value='10'/><Setter Property='MinHeight' Value='10'/>
    <Setter TargetName='PART_Track' Property='IsDirectionReversed' Value='False'/>
    <Setter TargetName='decrease' Property='Command' Value='ScrollBar.PageLeftCommand'/><Setter TargetName='increase' Property='Command' Value='ScrollBar.PageRightCommand'/>
   </Trigger>
  </ControlTemplate.Triggers>
 </ControlTemplate></Setter.Value></Setter>
</Style>
<Style TargetType='GridSplitter'>
 <Setter Property='Focusable' Value='False'/>
 <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='GridSplitter'>
  <Grid Background='Transparent'>
   <Border x:Name='line' Background='{TemplateBinding Background}' Width='1' HorizontalAlignment='Center' VerticalAlignment='Stretch'/>
  </Grid>
  <ControlTemplate.Triggers>
   <Trigger Property='ResizeDirection' Value='Rows'><Setter TargetName='line' Property='Width' Value='Auto'/><Setter TargetName='line' Property='Height' Value='1'/><Setter TargetName='line' Property='HorizontalAlignment' Value='Stretch'/><Setter TargetName='line' Property='VerticalAlignment' Value='Center'/></Trigger>
   <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='line' Property='Background' Value='{DynamicResource AccentBrush}'/></Trigger>
   <Trigger Property='IsDragging' Value='True'><Setter TargetName='line' Property='Background' Value='{DynamicResource AccentBrush}'/></Trigger>
  </ControlTemplate.Triggers>
 </ControlTemplate></Setter.Value></Setter>
</Style>";

        const string MenuStyles=@"
<Style TargetType='ContextMenu'>
 <Setter Property='FontSize' Value='13'/><Setter Property='Foreground' Value='{DynamicResource TextBrush}'/><Setter Property='HasDropShadow' Value='False'/>
 <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='ContextMenu'>
  <Border Margin='0,0,12,14' Background='{DynamicResource SurfaceBrush}' BorderBrush='{DynamicResource LineBrush}' BorderThickness='1' CornerRadius='8' Padding='0,4' MinWidth='200'>
   <Border.Effect>"+Shadow+@"</Border.Effect>
   <StackPanel IsItemsHost='True' KeyboardNavigation.DirectionalNavigation='Cycle'/>
  </Border>
 </ControlTemplate></Setter.Value></Setter>
</Style>
<Style TargetType='MenuItem'>
 <Setter Property='Foreground' Value='{DynamicResource TextBrush}'/><Setter Property='FontSize' Value='13'/><Setter Property='FocusVisualStyle' Value='{x:Null}'/>
 <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='MenuItem'>
  <Border x:Name='bd' Background='Transparent' CornerRadius='5' Padding='10,6,10,6' Margin='4,0'>
   <Grid>
    <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
    <ContentPresenter ContentSource='Header' RecognizesAccessKey='True' VerticalAlignment='Center'/>
    <TextBlock Grid.Column='1' Text='{TemplateBinding InputGestureText}' Foreground='{DynamicResource MutedBrush}' FontSize='12' Margin='28,0,0,0' VerticalAlignment='Center'/>
    <Path x:Name='arrow' Grid.Column='2' Data='M 0 0 L 3.5 3.5 L 0 7' Stroke='{DynamicResource MutedBrush}' StrokeThickness='1.4' Margin='14,0,0,0' VerticalAlignment='Center' Visibility='Collapsed'/>
    <Popup x:Name='PART_Popup' Grid.Column='2' IsOpen='{Binding IsSubmenuOpen, RelativeSource={RelativeSource TemplatedParent}}' Placement='Right' HorizontalOffset='6' VerticalOffset='-6' AllowsTransparency='True' Focusable='False' PopupAnimation='Fade'>
     <Border Margin='0,0,12,14' Background='{DynamicResource SurfaceBrush}' BorderBrush='{DynamicResource LineBrush}' BorderThickness='1' CornerRadius='8' Padding='0,4' MinWidth='180'>
      <Border.Effect>"+Shadow+@"</Border.Effect>
      <StackPanel IsItemsHost='True' KeyboardNavigation.DirectionalNavigation='Cycle'/>
     </Border>
    </Popup>
   </Grid>
  </Border>
  <ControlTemplate.Triggers>
   <Trigger Property='Role' Value='SubmenuHeader'><Setter TargetName='arrow' Property='Visibility' Value='Visible'/></Trigger>
   <Trigger Property='IsHighlighted' Value='True'><Setter TargetName='bd' Property='Background' Value='{DynamicResource HoverBrush}'/></Trigger>
   <Trigger Property='IsEnabled' Value='False'><Setter Property='Opacity' Value='0.4'/></Trigger>
  </ControlTemplate.Triggers>
 </ControlTemplate></Setter.Value></Setter>
</Style>
<Style TargetType='Separator'>
 <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='Separator'><Border Height='1' Margin='10,4' Background='{DynamicResource LineBrush}'/></ControlTemplate></Setter.Value></Setter>
</Style>
<Style x:Key='{x:Static MenuItem.SeparatorStyleKey}' TargetType='Separator'>
 <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='Separator'><Border Height='1' Margin='10,4' Background='{DynamicResource LineBrush}'/></ControlTemplate></Setter.Value></Setter>
</Style>
<Style TargetType='ToolTip'>
 <Setter Property='FontSize' Value='12'/><Setter Property='Foreground' Value='{DynamicResource ToolTipTextBrush}'/><Setter Property='HasDropShadow' Value='False'/>
 <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='ToolTip'>
  <Border Margin='0,0,8,10' Background='{DynamicResource ToolTipBrush}' CornerRadius='5' Padding='9,5' MaxWidth='420'>
   <Border.Effect><DropShadowEffect BlurRadius='10' ShadowDepth='2' Direction='270' Opacity='0.18' Color='#000000'/></Border.Effect>
   <ContentPresenter><ContentPresenter.Resources><Style TargetType='TextBlock'><Setter Property='TextWrapping' Value='Wrap'/></Style></ContentPresenter.Resources></ContentPresenter>
  </Border>
 </ControlTemplate></Setter.Value></Setter>
</Style>
<Style TargetType='Expander'>
 <Setter Property='Foreground' Value='{DynamicResource TextBrush}'/>
 <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='Expander'>
  <DockPanel>
   <ToggleButton DockPanel.Dock='Top' Focusable='True' Cursor='Hand' IsChecked='{Binding IsExpanded, Mode=TwoWay, RelativeSource={RelativeSource TemplatedParent}}' FocusVisualStyle='{x:Null}'>
    <ToggleButton.Template><ControlTemplate TargetType='ToggleButton'>
     <Border x:Name='bd' Background='Transparent' CornerRadius='5' Padding='0,6'>
      <DockPanel>
       <Path x:Name='chevron' DockPanel.Dock='Right' Data='M 0 0 L 4 4 L 8 0' Stroke='{DynamicResource MutedBrush}' StrokeThickness='1.4' VerticalAlignment='Center' Margin='0,0,4,0' RenderTransformOrigin='0.5,0.5'/>
       <ContentPresenter VerticalAlignment='Center'/>
      </DockPanel>
     </Border>
     <ControlTemplate.Triggers><Trigger Property='IsChecked' Value='True'><Setter TargetName='chevron' Property='RenderTransform'><Setter.Value><RotateTransform Angle='180'/></Setter.Value></Setter></Trigger></ControlTemplate.Triggers>
    </ControlTemplate></ToggleButton.Template>
    <ContentPresenter ContentSource='Header' TextElement.FontWeight='SemiBold' TextElement.FontSize='13'/>
   </ToggleButton>
   <ContentPresenter x:Name='body' Visibility='Collapsed' Margin='0,6,0,0'/>
  </DockPanel>
  <ControlTemplate.Triggers><Trigger Property='IsExpanded' Value='True'><Setter TargetName='body' Property='Visibility' Value='Visible'/></Trigger></ControlTemplate.Triggers>
 </ControlTemplate></Setter.Value></Setter>
</Style>";

        internal static string TemplatesXaml
        {
            get{return "<ResourceDictionary xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'>"+ButtonStyles+InputStyles+ListStyles+MenuStyles+"</ResourceDictionary>";}
        }
        public static void Install(Window window)
        {
            window.Resources.MergedDictionaries.Add((ResourceDictionary)XamlReader.Parse(TemplatesXaml));
            window.FontFamily=UiFont;window.FontSize=13;window.UseLayoutRounding=true;
            TextOptions.SetTextFormattingMode(window,TextFormattingMode.Display);
        }

        // Palette per theme: surface, panel, hover, pressed, line, controlLine, text, muted, faint, accent.
        static string[] Palette(string theme)
        {
            switch(theme)
            {
                case "warm":return new[]{"#FCFAF6","#F3F0E9","#EAE6DD","#E0DBD0","#E5E0D6","#D3CCBF","#2A2621","#6B6358","#857C70","#3D5A88"};
                case "lilac":return new[]{"#FCFCFE","#F3F3F7","#EAEAF1","#E0E0E9","#E3E3EA","#CFCFDB","#23222C","#646277","#7F7D95","#5A4D96"};
                case "dark":return new[]{"#1D2022","#161819","#2A2E31","#33383B","#2D3134","#3B4044","#E2E5E3","#9AA19D","#7D8581","#83C4AB"};
                default:return new[]{"#FFFFFF","#F5F6F4","#ECEEEB","#E2E5E1","#E4E7E3","#CED3CF","#1D2320","#5F6863","#7A837E","#2B6A55"};
            }
        }
        public static void Apply(Window window,Settings settings)
        {
            string theme=settings.Theme;bool dark=theme=="dark";
            var p=Palette(theme);
            string surface=p[0],panel=p[1],hover=p[2],pressed=p[3],line=p[4],controlLine=p[5],text=p[6],muted=p[7],faint=p[8],accent=p[9];
            if(!String.IsNullOrEmpty(settings.Accent))
            {
                accent=settings.Accent;
                // A dark ink picked in a light theme stays legible on the dark surface.
                if(dark && Luminance(accent)<0.2)accent=Mix(accent,"#FFFFFF",0.45);
            }
            string onAccent=Luminance(accent)>0.36?"#14181A":"#FFFFFF";
            var r=window.Resources;
            r["SurfaceBrush"]=Brush(surface);r["PanelBrush"]=Brush(panel);r["HoverBrush"]=Brush(hover);r["PressedBrush"]=Brush(pressed);
            r["LineBrush"]=Brush(line);r["ControlLineBrush"]=Brush(controlLine);r["TextBrush"]=Brush(text);r["MutedBrush"]=Brush(muted);r["FaintBrush"]=Brush(faint);
            r["AccentBrush"]=Brush(accent);r["OnAccentBrush"]=Brush(onAccent);r["AccentSoftBrush"]=Brush(Mix(surface,accent,dark?0.2:0.1));
            var selection=new SolidColorBrush(ColorOf(accent)){Opacity=dark?0.32:0.2};selection.Freeze();r["SelectionBrush"]=selection;
            r["ToolTipBrush"]=Brush(dark?"#E2E5E3":"#2A2F2D");r["ToolTipTextBrush"]=Brush(dark?"#1D2022":"#F4F6F5");
            string[] tokens = { "CodeBackground", "TableHeader", "Rule", "QuoteBorder", "QuoteText", "SyntaxComment", "SyntaxString", "SyntaxNumber", "SyntaxKeyword", "SyntaxAttribute", "SyntaxHeading", "EditorLineHighlight" };
            string[] content = { "#F3F5F3", "#F5F6F4", "#E4E7E3", "#B4BFB9", "#56605B", "#6A736E", "#2F7048", "#9A4F1F", "#3E55A0", "#7A4E8E", "#2B6A55", "#F6F8F6" };
            if (theme == "warm")
                content = new[] { "#F3EFE7", "#F3F0E9", "#E5E0D6", "#C9BCA7", "#645C51", "#776E61", "#5C6B26", "#9A4A22", "#3D5A88", "#7D4C7E", "#6B4E2A", "#F7F4EE" };
            if (theme == "lilac")
                content = new[] { "#F1F1F6", "#F3F3F7", "#E3E3EA", "#B8B5CD", "#5E5C70", "#6E6C80", "#2E6D5A", "#9B4D63", "#5A4D96", "#3F6290", "#4B4180", "#F5F5FA" };
            if (dark)
                content = new[] { "#25292B", "#232729", "#33383B", "#4D5652", "#AAB2AE", "#8D9692", "#8CCB9E", "#E3A774", "#9EB0F0", "#CDA2E0", "#83C4AB", "#23272A" };
            for (int index = 0; index < tokens.Length; index++)
                r[tokens[index]] = Brush(content[index]);
            r["SyntaxText"] = Brush(text);
            string[] diff = dark ? new[] { "#20372C", "#40292D", "#9AD8AE", "#F2AFB5" }
                : theme == "warm" ? new[] { "#EDF1E5", "#F7ECE5", "#3E6840", "#963F34" }
                : theme == "lilac" ? new[] { "#E9F1EC", "#F5EAF0", "#34684F", "#943F65" }
                : new[] { "#E8F3EC", "#FAEEEE", "#2A6547", "#963B3B" };
            string[] diffTokens = { "DiffAddedBackground", "DiffRemovedBackground", "DiffAddedText", "DiffRemovedText" };
            for (int index = 0; index < diffTokens.Length; index++) r[diffTokens[index]] = Brush(diff[index]);
            if(!window.AllowsTransparency)window.SetResourceReference(Window.BackgroundProperty,"SurfaceBrush");window.SetResourceReference(Window.ForegroundProperty,"TextBrush");
        }
        internal static string[] PreviewColors(string theme){var p=Palette(theme);return new[]{p[1],p[0],p[9],p[6],p[4]};}
        public static T ContentToken<T>(T element,DependencyProperty property,string token) where T:FrameworkContentElement
        {
            element.SetResourceReference(property,token);
            return element;
        }
        public static IconView Icon(string glyph,double size=16)
        {
            return new IconView(glyph,size);
        }
        public static Button Button(string glyph,string label,Action click)
        {
            bool labelled=!String.IsNullOrEmpty(label);var content=new StackPanel{Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center};if(glyph!=null){var icon=Icon(glyph,16);icon.Margin=new Thickness(0,0,labelled?7:0,0);content.Children.Add(icon);}
            if(labelled)content.Children.Add(new TextBlock{Text=label,Tag="ButtonLabel",VerticalAlignment=VerticalAlignment.Center});
            var button=new Button{Content=content,MinHeight=30};if(!labelled && glyph!=null){button.Width=30;button.Height=30;button.Padding=new Thickness(0);}if(labelled){button.ToolTip=label;AutomationProperties.SetName(button,label);}button.Click+=delegate{click();};return button;
        }
        // Accent-filled call to action, used once per dialog for the confirming choice.
        public static Button Primary(Button button){button.SetResourceReference(FrameworkElement.StyleProperty,"PrimaryButton");return button;}
        public static Button Secondary(Button button){button.SetResourceReference(FrameworkElement.StyleProperty,"SecondaryButton");return button;}
        public static Button Styled(Button button,string style){button.SetResourceReference(FrameworkElement.StyleProperty,style);return button;}
        public static void Compact(Button button,bool compact){var content=button.Content as StackPanel;if(content==null)return;foreach(var child in content.Children){var text=child as TextBlock;if(text!=null && (string)text.Tag=="ButtonLabel")text.Visibility=compact?Visibility.Collapsed:Visibility.Visible;var icon=child as IconView;if(icon!=null)icon.Margin=new Thickness(0,0,compact?0:7,0);}button.Padding=compact?new Thickness(0):new Thickness(10,6,10,6);}
        public static void Tint(Button button,string token){var content=button.Content as StackPanel;if(content==null)return;foreach(var child in content.Children){var icon=child as IconView;if(icon!=null)icon.SetResourceReference(Control.ForegroundProperty,token);}}
        internal static string FileGlyph(string name,bool folder)
        {
            string extension=System.IO.Path.GetExtension(name).ToLowerInvariant();
            if(folder)return "folder";
            if(extension==".css")return "hash";
            if(extension==".json")return "braces";
            if(extension==".md" || extension==".txt" || extension==".markdown" || extension==".log")return "file-text";
            return "file-code";
        }
        public static FrameworkElement FileLabel(string name,bool folder=false)
        {
            var panel=new Grid{VerticalAlignment=VerticalAlignment.Center};panel.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(22)});panel.ColumnDefinitions.Add(new ColumnDefinition());
            var icon=new IconView(FileGlyph(name,folder),15){HorizontalAlignment=HorizontalAlignment.Left};icon.SetResourceReference(Control.ForegroundProperty,folder?"FaintBrush":"MutedBrush");panel.Children.Add(icon);
            var text=new TextBlock{Text=name,VerticalAlignment=VerticalAlignment.Center,TextTrimming=TextTrimming.CharacterEllipsis};Grid.SetColumn(text,1);panel.Children.Add(text);return panel;
        }
        public static Border Line(bool vertical=false){var result=new Border{Width=vertical?1:Double.NaN,Height=vertical?Double.NaN:1};result.SetResourceReference(Border.BackgroundProperty,"LineBrush");return result;}
        // "保存  Ctrl+S" becomes a header with a right-aligned, muted shortcut column.
        public static MenuItem Menu(string label,Action action)
        {
            var item=new MenuItem{Header=label};
            int split=label==null?-1:label.IndexOf("  ",StringComparison.Ordinal);
            if(split>0){item.Header=label.Substring(0,split);item.InputGestureText=label.Substring(split).Trim();}
            item.Click+=delegate{action();};return item;
        }
        public static TextBlock Caption(string text,string token="MutedBrush",double size=12)
        {
            var block=new TextBlock{Text=text,FontSize=size,TextWrapping=TextWrapping.Wrap};block.SetResourceReference(TextBlock.ForegroundProperty,token);return block;
        }
        public static Border Popover(UIElement child,double width)
        {
            var outer=new Border{Child=child,Width=width,BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(10),Margin=new Thickness(12,4,16,20)};
            outer.SetResourceReference(Border.BackgroundProperty,"SurfaceBrush");outer.SetResourceReference(Border.BorderBrushProperty,"LineBrush");
            outer.Effect=new System.Windows.Media.Effects.DropShadowEffect{BlurRadius=28,ShadowDepth=8,Direction=270,Opacity=.17,Color=Color.FromRgb(16,24,20)};
            return outer;
        }
        // Small keyboard-key chip used by the empty state and palette footer.
        public static Border Key(string text)
        {
            var label=new TextBlock{Text=text,FontSize=11.5};label.SetResourceReference(TextBlock.ForegroundProperty,"TextBrush");
            var key=new Border{Child=label,Padding=new Thickness(6,1,6,2),CornerRadius=new CornerRadius(4),BorderThickness=new Thickness(1,1,1,2),HorizontalAlignment=HorizontalAlignment.Left,VerticalAlignment=VerticalAlignment.Center};
            key.SetResourceReference(Border.BorderBrushProperty,"ControlLineBrush");key.SetResourceReference(Border.BackgroundProperty,"SurfaceBrush");return key;
        }
    }
}
