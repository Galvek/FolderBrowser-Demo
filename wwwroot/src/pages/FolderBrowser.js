export default function FolderBrowser() {
    return `
        <div>
            Please enter a directory: 
            <input type="text" id="directoryPath" />
            <button type="button" OnClick="SubmitDirectoryClick();">Submit</button>
        </div>
        <div id="directory"></div>
    `;
}