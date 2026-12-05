# RED/GREEN harness: live coordinates follow the dragged monitor.
# Pure ASCII; Russian values are read from sources, never embedded as literals.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0

$src = Src 'MainWindow.Scheme.cs'

# The card is a Grid overlay; the live label lives in its first StackPanel child.
Check ($src.Contains('var overlay = new Grid();') -and $src.Contains('overlay.Children.Add(sp);') -and $src.Contains('border.Child = overlay;')) 'drag.cardOverlay'
Check ($src.Contains('Text = em.X + ", " + em.Y,')) 'drag.coordLabel'

# The live label is updated on every MouseMove, before the drop.
Check ($src.Contains('void SchemeBorder_MouseMove(object sender, MouseEventArgs e)')) 'drag.moveHandler'
Check ($src.Contains('var card = dragBorder.Child as Grid;') -and $src.Contains('card.Children[0] as StackPanel;')) 'drag.childLookup'
Check ($src.Contains('((TextBlock)sp.Children[2]).Text = nx + ", " + ny;')) 'drag.liveText'

Finalize
