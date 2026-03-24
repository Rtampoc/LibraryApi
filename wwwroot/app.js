const api = "/api/books";
const authorApi = "/api/authors";

let chart;

// Formats nullable API dates into a short browser-local date string.
function formatPublishedDate(value) {
    if (!value) return "";

    let date = new Date(value);
    if (Number.isNaN(date.getTime())) return value;

    return date.toLocaleDateString();
}

// Converts API dates into yyyy-MM-dd values for the date input control.
function toDateInputValue(value) {
    if (!value) return "";

    let date = new Date(value);
    if (Number.isNaN(date.getTime())) return "";

    return date.toISOString().split("T")[0];
}

// Shows or hides the shared page loader.
function showLoader(show) {
    $("#loader").toggle(show);
}

// Displays a short toast message for user feedback.
function toast(msg) {
    $("#toastMsg").text(msg);
    new bootstrap.Toast(document.getElementById('toast')).show();
}

// Dumps lookup API responses into the on-page JSON preview area.
function showApiResult(data) {
    $("#apiResult").text(JSON.stringify(data, null, 2));
}

// Loads active books, optionally filtered by the search box.
function loadBooks() {
    showLoader(true);

    let term = ($("#bookSearch").val() || "").trim();
    let url = term ? `${api}/search?q=${encodeURIComponent(term)}` : api;

    $.get(url, res => {
        let rows = "";

        if (!res.length) {
            rows = '<tr><td colspan="5" class="text-center text-muted">No active books found</td></tr>';
        }

        res.forEach(x => {
            rows += `
            <tr>
                <td>${x.title}</td>
                <td>${x.genre ?? ""}</td>
                <td>${formatPublishedDate(x.publishedDate)}</td>
                <td>${x.authorName}</td>
                <td>
                    <button class="btn btn-warning btn-sm" onclick="edit(${x.id})">Edit</button>
                    <button class="btn btn-outline-danger btn-sm" onclick="deactivateBook(${x.id})">Deactivate</button>
                </td>
            </tr>`;
        });

        $("#data").html(rows);
    }).fail(() => {
        toast("Failed to load books");
    }).always(() => {
        showLoader(false);
    });

    loadSummary();
}

// Loads inactive books for the recovery modal, including its own search filter.
function loadInactiveBooks() {
    let term = ($("#inactiveBookSearch").val() || "").trim();
    let url = term
        ? `${api}/search?q=${encodeURIComponent(term)}&includeInactive=true`
        : `${api}/inactive`;

    return $.get(url, res => {
        let rows = "";
        let inactiveBooks = res.filter(x => !x.isActive);

        if (!inactiveBooks.length) {
            rows = '<tr><td colspan="5" class="text-center text-muted">No deactivated books</td></tr>';
        } else {
            inactiveBooks.forEach(x => {
                rows += `
                <tr>
                    <td>${x.title}</td>
                    <td>${x.genre ?? ""}</td>
                    <td>${formatPublishedDate(x.publishedDate)}</td>
                    <td>${x.authorName}</td>
                    <td>
                        <button class="btn btn-outline-success btn-sm" onclick="reactivateBook(${x.id})">Activate</button>
                    </td>
                </tr>`;
            });
        }

        $("#inactiveData").html(rows);
    }).fail(() => {
        toast("Failed to load deactivated books");
    });
}

// Reuses the main table loader when the active-book search changes.
function searchBooks() {
    loadBooks();
}

// Fetches every active book and prints the raw response for quick testing.
function getAllBooks() {
    $.get(api, res => {
        showApiResult(res);
    }).fail(() => {
        toast("Failed to get all books");
    });
}

// Fetches a single book by id and prints the raw response.
function findBookById() {
    let id = $("#bookFindId").val();
    if (!id) return toast("Book ID required");

    $.get(`${api}/${id}`, res => {
        showApiResult(res);
    }).fail(xhr => {
        $("#apiResult").text(xhr.responseText || "Book not found");
    });
}

// Fetches every author and prints the raw response for quick testing.
function getAllAuthors() {
    $.get(authorApi, res => {
        showApiResult(res);
    }).fail(() => {
        toast("Failed to get all authors");
    });
}

// Fetches a single author by id and prints the raw response.
function findAuthorById() {
    let id = $("#authorFindId").val();
    if (!id) return toast("Author ID required");

    $.get(`${authorApi}/${id}`, res => {
        showApiResult(res);
    }).fail(xhr => {
        $("#apiResult").text(xhr.responseText || "Author not found");
    });
}

// Refreshes summary values shown above the table.
function loadSummary() {
    $.get(api + "/summary/total", res => {
        $("#totalBooks").text(res);
    });

    $.get(api + "/summary/genre", res => {
        drawChart(res);
    });
}

// Renders the grouped genre counts into the dashboard bar chart.
function drawChart(data) {
    let labels = data.map(x => x.genre);
    let values = data.map(x => x.count);

    if (chart) chart.destroy();

    chart = new Chart(document.getElementById("chart"), {
        type: 'bar',
        data: {
            labels: labels,
            datasets: [{ label: 'Books', data: values }]
        }
    });
}

// Loads author options used by the book create/edit form.
function loadAuthors() {
    return $.get(authorApi, res => {
        let options = "";
        res.forEach(a => {
            options += `<option value="${a.id}">${a.name}</option>`;
        });
        $("#authorId").html(options);
    }).fail(() => {
        toast("Failed to load authors");
    });
}

// Opens the book modal with a clean form.
function openModal() {
    clearForm();
    loadAuthors();
    $("#modal").modal("show");
}

// Opens the author creation modal with cleared inputs.
function openAuthorModal() {
    clearAuthorForm();
    $("#authorModal").modal("show");
}

// Opens the inactive-book modal after refreshing its contents.
function openInactiveBooksModal() {
    loadInactiveBooks();
    $("#inactiveBooksModal").modal("show");
}

// Loads one book into the modal so it can be edited.
function edit(id) {
    loadAuthors().done(() => {
        $.get(api + "/" + id, data => {
            $("#bookId").val(data.id);
            $("#title").val(data.title);
            $("#genre").val(data.genre);
            $("#publishedDate").val(toDateInputValue(data.publishedDate));
            $("#authorId").val(String(data.authorId));

            $("#modal").modal("show");
        }).fail(() => {
            toast("Failed to load book");
        });
    });
}

// Creates or updates a book based on whether the hidden id field is set.
function save() {
    let id = $("#bookId").val();

    let data = {
        title: $("#title").val(),
        genre: $("#genre").val(),
        publishedDate: $("#publishedDate").val() || null,
        authorId: parseInt($("#authorId").val())
    };

    if (!data.title) return toast("Title required");

    let method = id ? "PUT" : "POST";
    let url = id ? api + "/" + id : api;

    $.ajax({
        url: url,
        type: method,
        contentType: "application/json",
        data: JSON.stringify(data),
        success: () => {
            toast("Saved!");
            $("#modal").modal("hide");
            loadBooks();
        },
        error: xhr => {
            toast(xhr.responseText || "Save failed");
        }
    });
}

// Creates an author and refreshes the dropdown for book editing.
function saveAuthor() {
    let data = {
        name: $("#authorName").val(),
        email: $("#authorEmail").val()
    };

    if (!data.name) return toast("Author name required");

    $.ajax({
        url: authorApi,
        type: "POST",
        contentType: "application/json",
        data: JSON.stringify(data),
        success: res => {
            toast("Author saved!");
            $("#authorModal").modal("hide");
            loadAuthors().done(() => {
                $("#authorId").val(String(res.id));
            });
        },
        error: xhr => {
            toast(xhr.responseText || "Author save failed");
        }
    });
}

// Marks an active book inactive and refreshes both active/inactive lists.
function deactivateBook(id) {
    if (!confirm("Are you sure you want to deactivate this book?")) return;

    $.ajax({
        url: `${api}/${id}/status`,
        type: "PATCH",
        contentType: "application/json",
        data: JSON.stringify({ isActive: false }),
        success: () => {
            toast("Book deactivated");
            loadBooks();
            loadInactiveBooks();
        },
        error: xhr => {
            toast(xhr.responseText || "Status update failed");
        }
    });
}

// Restores an inactive book back into the active list.
function reactivateBook(id) {
    $.ajax({
        url: `${api}/${id}/status`,
        type: "PATCH",
        contentType: "application/json",
        data: JSON.stringify({ isActive: true }),
        success: () => {
            toast("Book activated");
            loadBooks();
            loadInactiveBooks();
        },
        error: xhr => {
            toast(xhr.responseText || "Status update failed");
        }
    });
}

// Resets all book form inputs back to their default state.
function clearForm() {
    $("#bookId").val("");
    $("#title").val("");
    $("#genre").val("");
    $("#publishedDate").val("");
}

// Resets author modal inputs.
function clearAuthorForm() {
    $("#authorName").val("");
    $("#authorEmail").val("");
}

// Loads initial lookup data when the dashboard first opens.
$(document).ready(() => {
    loadAuthors();
    loadBooks();
});
