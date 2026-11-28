var datatable;

$(document).ready(function () {
    loadTabledata();
});

function loadTabledata() {
    datatable = $('#tbldata').DataTable({ 
        "ajax": {
            "url": "/Admin/Product/GetAll"
        },
        "columns": [
            { "data": "title", "width": "15%" },
            { "data": "description", "width": "20%" },
            { "data": "isbn", "width": "15%" },
            { "data": "price", "width": "15%" },
            {
                "data": "id",
                "render": function (data) {
                    return `
                     <div class="text-center">
                        <a href="/Admin/Product/Upsert/${data}" class="btn btn-info btn-sm text-white mx-1" title="Edit">
                            <i class="fas fa-edit"></i> Edit
                        </a>
                        <a class="btn btn-danger btn-sm text-white mx-1" onclick="Delete('/Admin/Product/Delete/${data}')" title="Delete">
                            <i class="fas fa-trash-alt"></i> Delete
                        </a>
                    </div>`;
                },
                "width": "30%"
            }
        ]
    });
}

function Delete(url) {
    Swal.fire({
        title: "Are you sure?",
        text: "Once deleted, you will not be able to recover this data!",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        confirmButtonText: "Yes, delete it!"
    }).then((willdelete) => {
        if (willdelete.isConfirmed) {
            $.ajax({
                url: url,
                type: "DELETE",
                success: function (data) {
                    if (data.success) {
                        toastr.success(data.message);
                        datatable.ajax.reload();
                    }
                    else {
                        toastr.error(data.message);
                    }
                }
            });
        }
    });
}
