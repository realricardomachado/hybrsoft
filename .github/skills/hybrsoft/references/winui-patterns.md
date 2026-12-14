# WinUI 3 and MVVM Patterns

## MVVM

- `ObservableObject` implements `INotifyPropertyChanged`.
- `ViewModelBase` exposes common services and status/log helpers.
- `GenericListViewModel<TModel>` owns items, selection, layouts, refresh and deletion.
- `GenericDetailsViewModel<TModel>` owns edit, cancel, save, delete and validation.

Feature ViewModels commonly use:

```text
<Entity>ListViewModel
<Entity>DetailsViewModel
<Entity>MasterDetailsViewModel
<Entity>ListArgs
<Entity>DetailsArgs
```

Use `*MasterDetailsViewModel` when a detail view coordinates related lists or sections.

## ViewModel Lifecycle

Implement:

- `LoadAsync(args)`
- `Unload()`
- `Subscribe()`
- `Unsubscribe()`

On unload, release heavy collections and preserve navigation arguments.

## Messaging

Use `IMessageService` for cross-ViewModel updates.

Established message names include:

- `NewItemSaved`
- `ItemChanged`
- `ItemDeleted`
- `ItemsDeleted`
- `ItemRangesDeleted`
- `StatusMessage`
- `StatusError`
- `SuccessMessage`
- `WarningMessage`
- `ExternalModification`
- `ExternalDeletion`

Use `IContextService.RunAsync` before updating UI state from a background message.

## Models

UI models derive from `ObservableObject`.

Implement `Merge()` so edits can be copied back after a successful save.

Distinguish:

- `IsEmpty`: a placeholder or unavailable item.
- `IsNew`: an unsaved item.

## List and Grid Templates

Before adding alternate layouts, decide whether the entity has meaningful visual data, especially an image or photo.

- Use alternate list/grid layouts when records contain a photo or thumbnail that improves identification or is central to the feature.
- Lost & Found is the reference implementation for photo-based alternate layouts.
- Use list-only presentation for basic records without an image, such as permissions and roles.
- Do not enable `DataLayoutType.Grid` or `DataLayoutType.GridSmall` only as a stylistic option when the visual presentation adds no information.

Lost & Found is the reference for alternate data layouts.

Use:

- `HeaderTemplate` for list columns.
- `ItemListTemplate` for 32-pixel list rows.
- `ItemGridTemplate` for tile presentation.
- `ListTemplate`, `GridTemplate` and `GridSmallTemplate` to host reusable controls.
- `DataLayoutConverter` to switch templates by `DataLayoutType`.

Bind the `ContentControl.ContentTemplate` to the selected layout and keep `ItemsSource`, selection and commands identical across templates.

Use `ColumnWidthPicture`, `ColumnWidthID`, `ColumnWidthStatus`, `ColumnWidthDate` and other shared grid lengths from `App.xaml`.

## Reusable Data Controls

### DataList

Use `DataList` for single/multiple selection, a column header, virtualized list rows and list tooling.

It owns:

- toolbar;
- header;
- list selection;
- empty-state message;
- selected-item count.

### DataGrid

Use `DataGrid` for card/tile layouts.

It uses `AdaptiveGridView`, shared `GridItemStyle`, item height/width, selection and toolbar commands.

### Details

Use `Details` for:

- detail toolbar;
- edit/save/cancel/delete commands;
- scrollable form content;
- edit-mode state propagation;
- automatic focus behavior.

It discovers nested `IFormControl` elements and changes their visual state.

## Forms

Use these controls for editable fields:

- `FormTextBox`
- `FormPasswordBox`
- `FormNumberBox`
- `FormComboBox`
- `FormCalendarDatePicker`
- `FormAutoSuggestBox`

Every form control implements `IFormControl` and supports:

- `Auto`
- `ReadWrite`
- `ReadOnly`

Visual states are:

- `Idle`
- `Ready`
- `Focused`
- `Disabled`

### FormTextBox

Use `DataType` to restrict and format:

- `String`
- `Integer`
- `Decimal`
- `Double`

Use `Format` and `FormattedText` for display formatting. Numeric input is rejected by `BeforeTextChanging`; focus removes formatting and blur restores a valid numeric value.

### FormComboBox and FormCalendarDatePicker

In `Auto` mode:

- idle controls are subdued and read-only-looking;
- focus enters the active state;
- read-only mode disables interaction.

In themes, use Fluent control resources and the existing `TertiaryBrush`/`DefaultBrush` pattern.

### FormAutoSuggestBox

Use it as a form wrapper around `AutoSuggestBox`.

Forward:

- `TextChanged`
- `SuggestionChosen`
- `QuerySubmitted`

Preserve `DisplayText`, `TextMemberPath`, `ItemTemplate`, `ItemContainerStyle` and `ItemsSource`.

## Suggest Controls

Features ending in `*SuggestBox` use a consistent structure:

- expose `ExcludedKeys`;
- expose `Items`;
- expose `DisplayText`;
- expose `IsReadOnly`;
- expose `SelectedCommand`;
- load the first 20 matches;
- apply `Where` to exclude selected keys;
- sort by a deterministic field;
- use `args.CheckCurrent()` before assigning async results;
- clear `DisplayText` and execute selection behavior when text is cleared;
- use `Activator.CreateInstance` only for the existing synthetic clear-selection event pattern.

Reuse `RowItemStyle`, `ObjectToImageConverter`, `PersonPicture` and the standard `ItemTemplate`/`Border` structure.

## FluidGrid

Use `FluidGrid` for responsive form layouts.

Relevant properties:

- `Columns`
- `ColumnWidth`
- `MinColumnWidth`
- `MaxColumnWidth`
- `ColumnSpacing`
- `RowSpacing`
- attached `ColumnSpan`

When no fixed width is supplied, let the panel infer columns and reduce to one column for narrow areas. Use `ColumnSpan="2"` for section headers and full-width fields.

## Section and Card Styles

Use `Section` for list/detail containers.

## Detail Cards

Use the entity card as the visual summary beside the detail form.

- For photo/image entities, place the image at the top of the card and expose image editing only in edit mode.
- Lost & Found is the reference: `LostAndFoundDetails.xaml` contains `LostAndFoundCard`, and the card renders `PictureSource` in a 271-pixel image area. It overlays an edit affordance while `IsEditMode` is true and previews `NewPictureSource`.
- Student is the portrait reference: `StudentCard.xaml` renders `PictureSource` with `PersonPicture`, initials fallback and a circular edit overlay.
- For text-only entities, keep the card compact and omit image/media blocks. Permission and Role cards are the references.
- Keep the shared card structure: scrollable `StackPanel`, `CardSection`, `CardHeader`, `CardText`, `CardSeparator`, created/modified metadata and relevant identity fields.
- In edit mode, show an image overlay or dedicated picker control only when the entity supports image editing.
- Use `ObjectToImageConverter` for image sources and `NullToVisibilityConverter` for optional preview visibility.
- Use localized `GenericCardUserControl_Edit`, general metadata labels and feature-specific card labels.

Use shared styles:

- `DetailsViewSection`
- `CardSuperHeader`
- `CardHeader`
- `CardSection`
- `CardText`
- `CardSeparator`
- `FormsSection`
- `ColumnHeaderStyle`
- `ColumnValueStyle`
- `RowItemStyle`
- `GridItemStyle`

Do not duplicate visual constants locally when an app or style resource already exists.

## Themes and Resource Dictionaries

`App.xaml` merges application styles and converters.

`Themes/Generic.xaml` merges custom control theme dictionaries.

Custom control themes belong in `Themes/Controls`, while reusable page styles belong in `Styles`.

When adding a custom control:

- set `DefaultStyleKey`;
- provide a matching theme dictionary;
- merge it in `Themes/Generic.xaml`;
- use Fluent theme resources instead of fixed values where possible.

## Navigation and DI

Register ViewModel/View pairs in `Startup.ConfigureNavigation()`.

For each new menu feature, also add its ViewModel to `NavigationService.GetTypeViewModelByName()` and handle the selection in `MainShellViewModel`; pass the expected list args when navigating. Missing a ViewModel-name mapping can throw while building the navigation tree, leaving menu entries unloaded.

Register feature services and ViewModels in `ServiceLocator`. Keep navigation, DI, and authorization registrations in sync.

Add list and detail ViewModels to the appropriate per-feature branch in `AuthorizationService.CanAccessViewModel()`. Records features normally require their own reader permission and may allow `SecurityAdministration` as an override. Keep the final admin-only fallback for Administration-level menu entries and explicitly administrative features.

Desktop DI conventions:

- singleton: settings, lookup tables and shared feature services;
- scoped: context, navigation, common and title services;
- transient: ViewModels.

API conventions:

- singleton: settings;
- scoped: data factory, auth and feature services.

## Localization

Use `IResourceService`, `ResourceFiles`, `.resw` files and `x:Uid`.

Localized files already exist in `pt-BR` and `en-US` under `Strings`.

- Add every new visible string to both locale resource files; do not hard-code labels, status text, confirmations, errors, or warnings in XAML/ViewModels.
- Keep resource keys consistent with the consuming ViewModel type and `ResourceFiles` category, and keep each XAML `x:Uid` aligned with its UI resource key/property.
- After editing `.resw`, parse/validate the XML and build the WinUI project to catch resource/XAML integration errors.
