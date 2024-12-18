import { triggerAsyncId } from 'async_hooks';
import { PvfFile } from './Models/PvfFile';

import * as monaco from 'monaco-editor';

import './index.css';
import { PvfFileType } from './Models/Enums/PvfFileType';
const axios = require('axios');
// import win from './test'
/**
 * 当前PVF文件
 */
let CurrentPvfFile: PvfFile = new PvfFile();
CurrentPvfFile.FileType = PvfFileType.lst;


let editor = monaco.editor.create(document.body, {
	automaticLayout: true, //自动布局
	minimap: {
		enabled: true
	},
	scrollbar: {
		verticalScrollbarSize: 30
	},
	// roundedSelection: false, //设置选择区域是否有圆角
	// scrollBeyondLastLine: false, //设置是否可以滚动到最后一行之后
	// stickyTabStops: true, //使用tab
	// useTabStops: true,
	// folding: true,
	// showFoldingControls: 'mouseover',//显示折叠按钮方式
	// unfoldOnClickAfterEndOfLine: true,
	// mouseWheelZoom: true,//ctrl+滚轮 调整大小
	// dragAndDrop: true, //文本拖放
	// copyWithSyntaxHighlighting: false, // 是否应将语法突出显示复制到剪贴板中
	// tabSize: 4,
	// insertSpaces: true,//使用tab缩进
	// colorDecorators: true,
	// renderLineHighlight: 'line',
	// codeLens: false,
	// renderControlCharacters: true,
	// renderWhitespace: 'all',
});


//#region 定义外部访问的方法

//定义一个全局通用属性用来外部访问
declare global {
	interface Window {
		GetText: any,
		SetTheme: any,

	}
}

//这是我要在浏览器使用.NET调用的方法
window.GetText = function (): string {
	return editor.getValue();
}

let SetTheme = function (themeName) {
	monaco.editor.setTheme(themeName)
}
window.SetTheme = SetTheme;
//#endregion



//#region  注册语言
const LstLanguageName = "Lst";

//注册lst文件
monaco.languages.register({ id: 'ScriptLanguage' });
monaco.languages.setMonarchTokensProvider('ScriptLanguage', {
	tokenizer: {
		root: [
			{ regex: /\[[^\]]+?]/, action: { token: 'Section' } },//标签
			{ regex: '`', action: { token: 'String', next: '@String' } },//String
			{ regex: /^<\d+::\w+`[^`]*`>$/, action: { token: '@rematch', next: '@scriptKorString' } },//kor
			{ regex: /\d[\da-z\.]*/, action: { token: 'Digits' } },//int
			{ regex: /#PVF_File/, action: { token: 'Header' } },//关键字
			{ regex: /[]/, action: { token: 'FilePath' } },//关键字

		],
		String: [
			{ regex: '`', action: { token: 'String', next: '@pop' } },
			{ regex: /[^`]+/, action: { token: 'String' } },
		],
		scriptKorString: [
			{ regex: /^<\d+::\w+/, action: { token: 'scriptKorString' } },//
			{ regex: />$/, action: { token: 'scriptKorString', next: '@pop' } },
			{ regex: /`[^`]*`/, action: { token: 'String' } },//
		]
	}
});

//PVF脚本语言主题 暗黑
monaco.editor.defineTheme('ThemeScriptDark', {
	base: 'vs-dark',
	inherit: true,
	rules: [
		{ token: 'Section', foreground: '#f92672' },
		{ token: 'Digits', foreground: '#b5cea8' },
		{ token: 'String', foreground: '#af7a66', fontStyle: 'bold' },
		{ token: 'Header', foreground: '#808080', fontStyle: 'bold' },
		{ token: "scriptKorString", foreground: '#af7a66', fontStyle: 'bold' },
		{ token: "FilePath", foreground: "#f92672" }
	],
	colors: {
		'editor.foreground': '#FFFFFF'
	}
});


// console.log(GetText());
const instance = axios.create({
	baseURL: 'http://localhost:27000/Api/PvfUtiltiy',
	timeout: 10000,
	// headers: {'X-Custom-Header': 'foobar'}
});




//  直接使用创建出来的insance发请求
instance({
	url: '/GetFileContent?filePath=equipment/equipment.lst'
}).then(value => {
	let str: string = value.data;
	// console.log(str)
	let model = monaco.editor.createModel(value.data.Data, 'ScriptLanguage')
	editor.setModel(model);
	// console.log(GetText());
	SetTheme('ThemeScriptDark');

})
// console.log(GetText());
var commandId = editor.addCommand(
	0,
	function () {
		// services available in `ctx`
		alert('my command is executing!');
	},
	''
);
const textPosition = editor.getPosition();
const currentModel = editor.getModel();
monaco.languages.registerCodeLensProvider('ScriptLanguage', {
	provideCodeLenses: function (model, token) {

		let rang = editor.getVisibleRanges();
		// console.log(rangs[0]);
		return {
			lenses: [

				{
					range: {
						startLineNumber: 0,
						startColumn: 9,
						endLineNumber: 0,
						endColumn: 9
					},
					id: 'First Line',
					command: {
						id: commandId,
						title: 'First Line',
						tooltip: 'Ctrl+鼠标左键跳转'
					}
				},
			],
			dispose: () => { }
		};
	},
	resolveCodeLens: function (model, codeLens, token) {
		console.log("??");
		console.log(codeLens.range);
		return codeLens;
	}
});


monaco.languages.registerHoverProvider('ScriptLanguage', {
	provideHover: function (model, position) {
		var t= getValueAtPoint(model,position);
		console.log(t);

		let data = monaco.editor.tokenize(model.getLineContent(position.lineNumber), 'ScriptLanguage');
		// console.log(data);

		let rs = GetHigSection(position.lineNumber, 'ScriptLanguage', 'String', position.column);
		// console.log(rs);
		//  const word = document.getWordAtPosition(position).word;
		return {
			range: new monaco.Range(
				position.lineNumber,
				data[0][2].offset + 2,
				position.lineNumber,
				model.getLineMaxColumn(position.lineNumber) - 1
			),
			contents: [

				{
					value: null,
					supportHtml: true,
					supportThemeIcons: true,


				},
				{
					value: '<span> <a href="www.baidu.com" target="_blank">打开链接</a> (Ctrl+单击) </span>',
					supportHtml: true,
					supportThemeIcons: true,
					isTrusted: true

				}
			]
		};
	}
});

//#region  Editor methods
//或许有用的一些方法 monaco.editor.colorizeModelLine
/**
 * 获取行高亮Section
 * @lineNumber 行号
 * @languageId 语言类型
 */
function GetLineTokenize(lineNumber: number, languageId: string) {
	let data = monaco.editor.tokenize(editor.getModel()?.getLineContent(lineNumber), languageId);
	return data;
}

function GetHigSection(lineNumber: number, languageId: string, colorName: string, offSet: number) {


	const LineTokenize = GetLineTokenize(lineNumber, languageId);
	if (LineTokenize == null || LineTokenize.length == 0) {
		return null;
	}
	const tokenList = LineTokenize[0];
	const type = colorName + '.' + languageId;
	const token = tokenList.find(it => it.type == type && offSet >= it.offset);
	if (token == null) {
		return null;
	}
	let model = editor.getModel();
	return new monaco.Range(lineNumber, token.offset, lineNumber, model.getLineMaxColumn(lineNumber));

}


//#endregion