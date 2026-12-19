/Shared/UI
├── Styles/
│ ├── Colors.xaml # Token warna (light/dark theme resources mirip CSS variables shadcn)
│ ├── Typography.xaml # Style TextBlock (padanan label.tsx, heading, muted text)
│ ├── Buttons.xaml # Variasi Button (Primary, Secondary, Outline, Ghost, Destructive)
│ ├── Cards.xaml # Style Border untuk Card (padanan card.tsx)
│ └── Inputs.xaml # Style seragam untuk TextBox, ComboBox, NumberBox
├── Controls/
│ ├── Separator.xaml # Garis pemisah horizontal/vertikal (padanan separator.tsx)
│ ├── EmptyState.xaml # (Bonus) Untuk tampilan kosong di DataGrid/List
│ ├── ToastHost.xaml # StackPanel overlay berisi InfoBar (padanan sonner.tsx)
│ └── ToggleGroup.xaml # Custom control untuk grup toggle (padanan toggle-group.tsx)
└── Services/
├── IDialogService.cs # Wrapper untuk ContentDialog (alert-dialog.tsx & dialog.tsx)
└── IToastService.cs # Interface untuk memicu ToastHost dari ViewModel
