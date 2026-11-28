var dt;

var lengthValues = [-1];
var lengthLabels = ["All"];

$(document).ready(function () {

    var numberWords = {
        2: "two",
        4: "four",
        6: "six",
        8: "eight",
        10: "ten",
        12: "twelve"
    };
    for (var i = 2; i <=12; i += 2) {
        lengthValues.push(i);
        lengthLabels.push(numberWords[i]);
       
    }

    
    lengthValues.push(-1);
    lengthLabels.push("All");

    loadTabledata();
});

function loadTabledata() {
    dt = $('#tbldata').DataTable({
        "lengthMenu": [lengthValues, lengthLabels],
        "ajax": {
            "url": "/Admin/Category/GetAll"
        },
        "columns": [
           
            {
                "data": "id",
                "render": function (data) {
                    return `
                    <div class="text-center">
                        <a href="/Admin/Category/Upsert/${data}" class="btn btn-info btn-sm text-white mx-1" title="Edit">
                            <i class="fas fa-edit"></i> Edit
                        </a>
                        
                    </div>`;
                },

                
            },
            {
                "data": "name",
                "width": "70%"
            },
           
            {
                "data": "id",
                "render": function (data) {
                    return `
                    <div class="text-center">
                        
                        <a class="btn btn-danger btn-sm text-white mx-1" onclick="Delete('/Admin/Category/Delete/${data}')" title="Delete">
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
                        dt.ajax.reload();
                    }
                    else {
                        toastr.error(data.message);
                    }
                }
            });
        }
    });
}