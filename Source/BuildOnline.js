const fs = require('fs');
process.chdir(__dirname);
function read(file) {
    return fs.readFileSync(file,'utf8').replace(/^\uFEFF/,'').replace(/\r\n/g,'\n');
}
const menu = read('Online/Menu.bat.in');
const engine = read('Online/OnlineEngine.cs');
const delta = read('ViviDelta.cs').replace(/^using .*;\n/gm,'');
const code = menu+'\n// LOCAL PATCH ENGINE\n'+engine+delta.trimStart();
if(/[^\x00-\x7F]/.test(code)) throw Error('Expected ASCII batch source');
fs.mkdirSync('dist',{recursive:true});
fs.writeFileSync('dist/Vivi_EN_Online.bat',code.replace(/\n/g,'\r\n'));

