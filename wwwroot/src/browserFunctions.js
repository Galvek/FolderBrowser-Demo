async function SubmitDirectoryClick() {
    const path = document.getElementById("directoryPath").value;
    BrowseToDirectory(path);
}

async function BrowseToDirectory(path) {
    DisplayDirectoryTable(await GetDirectory(path));
}

function DisplayDirectoryTable(directory) {
    if (directory) {
        document.getElementById("directory").innerHTML = `
        <div>
            <input class="searchBar" type="text" id="searchInput" placeholder="Search" />
            <button type="button" OnClick="SearchDirectory('${directory.fullName.replaceAll("\\", "//")}')">Search</button>
            <input type="file" id="fileInput" />
            <button type="button" OnClick="UploadFile('${directory.fullName.replaceAll("\\", "//")}')">Upload File</button>

            <table>
                <tr>
                    <th>Full Path</th>
                    <th>Type</th>
                    <th>Name</th>
                    <th>Size</th>
                    <th>Actions</th>
                </tr>
                ${directory.subDirectories.map(d => `
                    <tr>
                        <td>${d.fullName}</td>
                        <td>Folder</td>
                        <td>${d.name}</td>
                        <td>${ DisplayByteSize(d.sizeBytes) }</td>
                        <td>
                            <button type="button" OnClick="BrowseToDirectory('${d.fullName.replaceAll("\\", "//")}')">Browse</button>
                        </td>
                    </tr>
                `).join("")}
                ${directory.files.map(f => `
                    <tr>
                        <td>${f.fullName}</td>
                        <td>File</td>
                        <td>${f.name}</td>
                        <td>${ DisplayByteSize(f.sizeBytes) }</td>
                        <td><button type="button" OnClick="DownloadFile('${f.fullName.replaceAll("\\", "//")}')">Download</button></td>
                    </tr>
                `).join("")}
            </table>

            <br />

            <div>
                <table>
                    <tr>
                        <td>Folder Count: ${ directory.subDirectories.length }</td>
                        <td>File Count: ${ directory.files.length}</td>
                        <td>Size: ${ DisplayByteSize(directory.sizeBytes) }</td>
                    </tr>
                </table>
            </div>
        </div>
    `;
    }
}

async function GetDirectory(path) {
    try {
        const encodedPath = encodeURIComponent(path);
        const apiUrl = "/api/folder/directory?path=" + encodedPath;
        const response = await fetch(apiUrl);
        if (!response.ok) {
            throw new Error("Failed to fetch directory: " + path);
        }

        return await response.json();
    } catch (err) {
        console.error(err);
        return undefined;
    }
}

async function DownloadFile(filePath) {
    try {
        const encodedPath = encodeURIComponent(filePath);
        const apiUrl = "/api/folder/download?fullName=" + encodedPath;
        const response = await fetch(apiUrl);
        if (!response.ok) {
            throw new Error("Failed to download file: " + filePath);
        }

        const blob = await response.blob();

        const url = window.URL.createObjectURL(blob);

        const a = document.createElement("a");
        a.href = url;

        const contentDisposition = response.headers.get("Content-Disposition");
        //might need unique file name logic here
        let fileName = "downloaded-file";

        if (contentDisposition) {
            fileName = contentDisposition.split(";")[1].split("filename=")[1].replace(/"/g, "");
        }

        a.download = fileName;
        document.body.appendChild(a);
        a.click();

        a.remove();
        URL.revokeObjectURL(url);
    } catch (err) {
        console.error(err);
    }
}

async function UploadFile(path) {
    try {
        const fileInput = document.getElementById("fileInput");
        if (fileInput.files.length === 0) {
            throw new Error("No file selected for upload.");
        }

        const formData = new FormData();
        formData.append("file", fileInput.files[0]);

        const encodedPath = encodeURIComponent(path);
        const apiUrl = "/api/folder/upload?path=" + encodedPath;
        const response = await fetch(apiUrl, {
            method: "POST",
            body: formData
        });

        if (!response.ok) {
            throw new Error("Failed to upload file.");
        }

        const result = await response.json();

        //refresh the directory view
        DisplayDirectoryTable(result);
    } catch (err) {
        console.error(err);
    }
}

async function SearchDirectory(path) {
    try {
        const searchValue = document.getElementById("searchInput").value;

        if (searchValue === "") {
            BrowseToDirectory(path); //if the search value is cleared, go back to the current directory view
            return;
        }

        const encodedPath = encodeURIComponent(path);
        const apiUrl = "/api/folder/search?path=" + encodedPath + "&keyword=" + searchValue;
        const response = await fetch(apiUrl);

        const directory = await response.json();

        DisplayDirectoryTable(directory);
    } catch (err) {
        console.error(err);
    }
}

function DisplayByteSize(size) {
    //didn't add support for TB or larger
    sizes = ["bytes", "kB", "MB", "GB"];

    index = 0;
    //index check makes sure we only go up to GB to avoid undefined sizes
    while (size >= 1024 && index < sizes.length) {
        size = size / 1024;
        index = index + 1;
    }

    return size + sizes[index];
}