import { triggerAsyncId } from 'async_hooks';
import { PvfFile } from './Models/PvfFile';

import * as monaco from 'monaco-editor';

import './index.css';
import { PvfFileType } from './Models/Enums/PvfFileType';
const axios = require('axios');
//https://github.com/microsoft/monaco-editor/issues/794
// import win from './test'
/**
 * 当前PVF文件
 */
let CurrentPvfFile: PvfFile = new PvfFile();
CurrentPvfFile.FileType = PvfFileType.lst;


let editor = monaco.editor.createDiffEditor(document.body, {
	originalEditable: true,//左侧编辑器可编辑
	automaticLayout: true, //自动布局
	renderSideBySide: true,//是否并排渲染差异比较器
	dropIntoEditor:{
		enabled:true
	},
	minimap: {
		enabled: true
	},
	scrollbar: {
		verticalScrollbarSize: 30
	},
	roundedSelection: false, //设置选择区域是否有圆角
	scrollBeyondLastLine: false, //设置是否可以滚动到最后一行之后
	stickyTabStops: true, //使用tab
	useTabStops: true,
	folding: true,
	showFoldingControls: 'mouseover',//显示折叠按钮方式
	unfoldOnClickAfterEndOfLine: true,
	mouseWheelZoom: true,//ctrl+滚轮 调整大小
	dragAndDrop: true, //文本拖放
	copyWithSyntaxHighlighting: false, // 是否应将语法突出显示复制到剪贴板中
	colorDecorators: true,
	renderLineHighlight: 'line',
	codeLens: false,
	renderControlCharacters: true,
	renderWhitespace: 'all',
});



//#region 定义外部访问的方法

//定义一个全局通用属性用来外部访问
declare global {
	interface Window {
		GetText: any,
		SetTheme: any,
		SetLeftEditorText: any,
		SetRightEditorText: any,
		GetLineChanges: any,
		GetLeftDocumentCurrentLineNumber: any,
		GetRightDocumentCurrentLineNumber: any,
		GoToNextDiffLine: any,
		GetLeftDocumentText:any,
		GetRightDocumentText:any
	}
}



let SetTheme = function (themeName) {
	monaco.editor.setTheme(themeName)
}
window.SetTheme = SetTheme;
//#endregion



//#region  注册语言
const LstLanguageName = "Lst";

//#region  注册Script文件语言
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


//PVF脚本语言主题 浅色
monaco.editor.defineTheme('ThemeScriptLight', {
	base: 'vs',
	inherit: true,
	rules: [
		{ token: 'Section', foreground: '#f92672', fontStyle: '20' },
		{ token: 'Digits', foreground: '#5b2da8' },
		{ token: 'String', foreground: '#a31515' },
		{ token: 'Header', foreground: '#808080', fontStyle: 'bold' },
		{ token: "scriptKorString", foreground: '#a31515', fontStyle: 'bold' }
	],
	colors: {
		'editor.foreground': '#000000'
	}
});

//#endregion


//#region  注册 松鼠脚本语言
monaco.languages.register({ id: 'Squirrel' });
//配置 松鼠脚本高亮语法解析器
monaco.languages.setLanguageConfiguration('Squirrel', {
	comments: {
		lineComment: "//",
		blockComment: ["/*", "*/"]
	},
	brackets: [
		["{", "}"],
		["[", "]"],
		["(", ")"]
	],
	autoClosingPairs: [
		{ open: "[", close: "]" },
		{ open: "{", close: "}" },
		{ open: "(", close: ")" },
		{ open: "'", close: "'", notIn: ["string", "comment"] },
		{ open: '"', close: '"', notIn: ["string"] }
	],
	surroundingPairs: [
		{ open: "{", close: "}" },
		{ open: "[", close: "]" },
		{ open: "(", close: ")" },
		{ open: '"', close: '"' },
		{ open: "'", close: "'" }
	],
	folding: {
		markers: {
			start: new RegExp("/\\*\\*|\\{\\s*$"),
			end: new RegExp("\\*\\*/|^\\s*\\}")
		}
	}
});

monaco.languages.setMonarchTokensProvider('Squirrel', {
	ignoreCase: false,//区分大小写
	includeLF: false,
	tokenizer: {
		root: [
			//无效字符
			{ regex: /[ \t\r\n]+/, action: { token: '' } },
			//注释
			{ regex: /\/\*/, action: { token: 'comment', next: '@comment' } },
			{ regex: /\/\/.*\\$/, action: { token: 'comment', next: '@lineComment' } },
			{ regex: /\/\*\*(?!\/)/, action: { token: 'comment', next: '@docComment' } },
			{ regex: /\/\/.*$/, action: { token: 'comment' } },
			//字符串
			{ regex: /@"/, action: { token: 'string', next: '@stringEscape' } },//转义字符串
			{ regex: /"([^"\\]|\\.)*$/, action: { token: 'string' } },
			{ regex: /"/, action: { token: 'string', next: '@string' } },
			{ regex: /'[^\\']'/, action: { token: 'string' } },
			{ regex: /(')(@escapes)(')/, action: { token: 'string' } },
			{ regex: /'/, action: { token: 'string' } },

			//数值
			{ regex: /\d*\d+[eE]([\-+]?\d+)?(@floatsuffix)/, action: { token: "number" } },
			{ regex: /\d*\.\d+([eE][\-+]?\d+)?(@floatsuffix)/, action: { token: "number" } },
			{ regex: /0[xX][0-9a-fA-F']*[0-9a-fA-F](@integersuffix)/, action: { token: "number" } },
			{ regex: /0[0-7']*[0-7](@integersuffix)/, action: { token: "number" } },
			{ regex: /0[bB][0-1']*[0-1](@integersuffix)/, action: { token: "number" } },
			{ regex: /\d[\d']*\d(@integersuffix)/, action: { token: "number" } },
			{ regex: /\d(@integersuffix)/, action: { token: "number" } },
			//方法匹配
			{ regex: "^\\s*(function)\\s*([a-zA-Z0-9_]*)\\s*\\([a-zA-Z0-9_ \t,]+\\)", action: { token: "@rematch", next: "functionDeclaration" } },
			{ regex: /\b[a-zA-Z_]\w*\b\s*\(/, action: { token: "@rematch", next: "function" } },
			//大写关键字匹配
			{ regex: /\b[A-Z_][A-Z0-9_]*\b/, action: { token: "keyword.uppercase" } },
			//关键字匹配
			{
				regex: /\b[a-zA-Z_]\w*\b/, action: {
					cases: {
						'@keywordControls': 'keyword.control',
						'@keywords': 'keyword',
						'@default': 'keyword.else',
					}
				}
			},
			//运算符
			{ regex: "!|%|&|\\*|\\-\\-|\\-|\\+\\+|\\+|==|=|!=|<=|>=|<=>|<-|>>>|<<|>>|!|&&|\\|\\||\\?\\:|\\*=|(?<!\\()/=|%=|\\+=|\\-=|&=|%=", action: { token: 'operators' } },

			//{
			//    regex: /[=><!~?:&|+\-*\/\^%]+/, action: {
			//        cases: {
			//            '@operators': 'operators',
			//            '@default': '@rematch',
			//        }
			//    }
			//},
		],
		comment: [
			[/[^\/*]+/, "comment"],
			[/\*\//, "comment", "@pop"],
			[/[\/*]/, "comment"]
		],
		lineComment: [
			[/.*[^\\]$/, "comment", "@pop"],
			[/[^]+/, "comment"]
		],
		docComment: [
			[/[^\/*]+/, "comment"],
			[/\*\//, "comment", "@pop"],
			[/[\/*]/, "comment"]
		],
		string: [
			[/[^\\"]+/, "string"],
			[/@escapes/, "stringEscape"],
			[/\\./, "stringEscape"],
			[/"/, "string", "@pop"]
		],
		stringEscape: [
			[/[^"]+/, "string"],
			[/""/, "stringEscape"],
			[/"/, "string", '@pop'],
		],
		//方法声明
		functionDeclaration: [
			{ regex: /\)/, action: { token: "@rematch", next: '@pop' } },
			{ regex: /function/, action: { token: "keyword" } },
			{ regex: /\b[a-zA-Z_]\w*\b\s*\(/, action: { token: "@rematch", next: "function" } },
			{ regex: /\b[a-zA-Z_]\w*\b/, action: { token: "parameter" } },
		],
		//方法
		function: [
			{
				regex: /\b[a-zA-Z_]\w*\b/, action: {
					cases: {
						'@keywordControls': { token: "keyword.control", next: "@pop" },//关键字 控制
						'@keywords': { token: "keyword", next: "@pop" },//关键字
						'@default': { token: "function", next: "@pop" }//其他则是方法
					}
				}
			},
		],
	},
	// brackets: [
	//     { token: "delimiter.curly", open: "{", close: "}" },
	//     { token: "delimiter.parenthesis", open: "(", close: ")" },
	//     { token: "delimiter.square", open: "[", close: "]" },
	//     { token: "delimiter.angle", open: "<", close: ">" }
	// ],
	//字符
	escapes: /\\(?:[abfnrtv\\"']|x[0-9A-Fa-f]{1,4}|u[0-9A-Fa-f]{4}|U[0-9A-Fa-f]{8})/,
	//整数
	integersuffix: /([uU](ll|LL|l|L)|(ll|LL|l|L)?[uU]?)/,
	//浮点数
	floatsuffix: /[fFlL]?/,
	//控制关键字
	keywordControls: [
		"if",
		"else",
		"while",
		"do",
		"switch",
		"case",
		"break",
		"for",
		"foreach",
		"return",
		"throw",
		"yield",
		"continue",
		"catch",
		"resume",
		"default",
	],
	//关键字
	keywords: [
		"class",
		"clone",
		"const",
		"delegate",
		"delete",
		"enum",
		"extends",
		"function",
		"in",
		"local",
		"null",
		"this",
		"typeof",
		"parent",
		"yield",
		"constructor",
		"vargc",
		"vargv",
		"instanceof",
		"true",
		"false",
		"static",
	],
	//运算符
	operators: [
		"!",
		"!=",
		"||",
		"==",
		"&&",
		"<=",
		"=>",
		">",
		"+",
		"+=",
		"-",
		"-=",
		"/",
		"/=",
		"*",
		"*=",
		"%",
		"%=",
		"++",
		"--",
		"<-",
		"=",
		"&",
		"^",
		"|",
		"~",
		">>",
		"<<",
		">>>",
	],
});

// 松鼠脚本 暗黑高亮
monaco.editor.defineTheme("ThemeSquirrelDark", {
	base: 'vs-dark',
	inherit: true,
	rules: [
		{ token: 'comment', foreground: '#6a8a35' },
		{ token: 'number', foreground: '#b5cea8' },
		{ token: 'String', foreground: '#af7a66', fontStyle: 'bold' },
		{ token: 'function', foreground: "#DCDCAA" }

	],
	colors: {
		'editor.foreground': '#FFFFFF'
	}
});

// 松鼠脚本 浅色高亮
monaco.editor.defineTheme("ThemeSquirrelLight", {
	base: 'vs',
	inherit: true,
	rules: [
		{ token: 'comment', foreground: '#008000' },
		{ token: 'number', foreground: '#00008B' },
		{ token: 'String', foreground: '#FFD69D85', fontStyle: 'bold' },
		{ token: 'function', foreground: "#DCDCAA" }

	],
	colors: {
		'editor.foreground': '#000000'
	}
});



//#endregion

let leftModel = monaco.editor.createModel("", "Squirrel");
let rightModel = monaco.editor.createModel("", "Squirrel");
editor.setModel({
	original: leftModel,
	modified: rightModel
});

leftModel.setValue("666\nasdfsadf\nasdfasdf\n2werwer\nwqerqwer\mwqerqwer");
rightModel.setValue("777");
let SetModel = function () {
	editor.setModel({
		original: leftModel,
		modified: rightModel
	});
};
/**
 * 设置差异比较器左侧内容
 * @language 语言类型
 */
window.SetLeftEditorText = function (text: string, language: string) {
	leftModel = monaco.editor.createModel(text, language);
	SetModel();
}
window.SetRightEditorText = function (text: string, language: string) {
	rightModel = monaco.editor.createModel(text, language);
	SetModel();
}
window.GetLineChanges = function () {
	return monaco.editor.getDiffEditors()[0].getLineChanges();
}

window.GetLeftDocumentText = function():string{
	return leftModel.getValue();
}

window.GetRightDocumentText = function():string{
	return rightModel.getValue();
}
function GetLeftDocumentCurrentLineNumber(): number {
	return editor.getPosition().lineNumber;
}
window.GetLeftDocumentCurrentLineNumber = GetLeftDocumentCurrentLineNumber;


//转到下一个差异行
window.GoToNextDiffLine = function () {
	var linChanges = monaco.editor.getDiffEditors()[0].getLineChanges();
	// console.log(linChanges	);
	var currentLineNumber = editor.getPosition().lineNumber;
	if (linChanges == null) return;
	let nextLineNumber=-1;
	for (var i = 0; i < linChanges.length; i++) {
		var diffInfo = linChanges[i];
		if (diffInfo.modifiedStartLineNumber ==currentLineNumber && currentLineNumber<diffInfo.modifiedEndLineNumber) {
			nextLineNumber=currentLineNumber + 1;
			break;

			
		}else if (diffInfo.modifiedStartLineNumber> currentLineNumber) {
			nextLineNumber=diffInfo.modifiedStartLineNumber;
			break;

	
		}else if (currentLineNumber > diffInfo.modifiedStartLineNumber && currentLineNumber < diffInfo.modifiedEndLineNumber) {
			nextLineNumber=currentLineNumber + 1;
				break;
		}

	}
	if (nextLineNumber!= -1) {
		
		editor.setPosition(new monaco.Position(nextLineNumber, 1));
		editor.revealLine(nextLineNumber)
	}else {
		// console.log("没找到");
	}
}