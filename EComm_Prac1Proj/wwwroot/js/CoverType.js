var dt;

$(document).ready(function () {
    loadTabledata();
});

function loadTabledata() {
    dt = $('#tbldata').DataTable({
        "ajax": {
            "url": "/Admin/CoverType/GetAll" 
        },
        "columns": [
            {
                "data": "name",
                "width": "70%"
            },
            {
                "data": "id",
                "render": function (data) {
                    return `
                    <div class="text-center">
                        <a href="/Admin/CoverType/Upsert/${data}" class="btn btn-info btn-sm text-white mx-1" title="Edit">
                            <i class="fas fa-edit"></i> Edit
                        </a>
                        <a class="btn btn-danger btn-sm text-white mx-1" onclick="Delete('/Admin/CoverType/Delete/${data}')" title="Delete">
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
        title: "Delete Data??",
        text: "Sure u want to delete data",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        confirmButtonText: "Yes, delete it!"
    }).then((willDelete) => {
        if (willDelete.isConfirmed) {
            $.ajax({
                url: url,
                type: "DELETE",
                success: function (data) {
                    if (data.success) {
                        toastr.success(data.message);
                        dt.ajax.reload();
                    } else {
                        toastr.error(data.message);
                    }
                }
            });
        }
    });
}