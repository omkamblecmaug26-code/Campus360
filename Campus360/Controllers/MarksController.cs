@model IEnumerable<Campus360.Models.Marks>

@{
    ViewData["Title"] = "Marks Management";
}

<div class="container mt-4">

    <h2>Marks Management</h2>

    <a asp-action="Create"
       class="btn btn-primary mb-3">
        + Add Marks
    </a>

    <table class="table table-bordered table-striped">
        <thead class="table-dark">
            <tr>
                <th>Student</th>
                <th>Subject</th>
                <th>Total</th>
                <th>Obtained</th>
                <th>Percentage</th>
                <th>Result</th>
                <th>Actions</th>
            </tr>
        </thead>

        <tbody>
            @foreach (var item in Model)
            {
                <tr>
                    <td>@item.Student?.Name</td>
                    <td>@item.SubjectName</td>
                    <td>@item.TotalMarks</td>
                    <td>@item.ObtainedMarks</td>
                    <td>@item.Percentage.ToString("F2")%</td>
                    <td>@item.Result</td>
                    <td>
                        <a asp-action="Edit"
                           asp-route-id="@item.MarksId"
                           class="btn btn-warning btn-sm">
                            Edit
                        </a>

                        <a asp-action="Details"
                           asp-route-id="@item.MarksId"
                           class="btn btn-info btn-sm">
                            View
                        </a>

                        <a asp-action="Delete"
                           asp-route-id="@item.MarksId"
                           class="btn btn-danger btn-sm">
                            Delete
                        </a>
                    </td>
                </tr>
            }
        </tbody>
    </table>
</div>
