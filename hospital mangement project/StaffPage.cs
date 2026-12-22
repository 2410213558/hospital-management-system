namespace hospital_mangement_project;

/// <summary>List page for Staff: search, add, edit (or double-click) and delete.</summary>
public partial class StaffPage : UserControl, IReloadable
{
    private readonly CrudController crud;

    public StaffPage()
    {
        InitializeComponent();
        crud = new CrudController(this, Entities.Staff, dataGrid, countLabel, () => new StaffEditForm());
    }

    public void Reload() => crud.Reload();

    private void searchTextBox_TextChanged(object? sender, EventArgs e) => crud.Filter(searchTextBox.Text);

    private void addButton_Click(object? sender, EventArgs e) => crud.Add();

    private void editButton_Click(object? sender, EventArgs e) => crud.EditSelected();

    private void deleteButton_Click(object? sender, EventArgs e) => crud.DeleteSelected();

    private void dataGrid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
            crud.EditSelected();
    }

    private void dataGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e) => UiStyle.ColorStatus(sender, e);

    private void dataGrid_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e) => crud.HideIdColumn();
}
