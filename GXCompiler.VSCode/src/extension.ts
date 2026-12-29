import { execFile } from "node:child_process";
import { promisify } from "node:util";
import * as vscode from "vscode";
import { LanguageClient } from "vscode-languageclient/node";

const DOWNLOAD_URL = "https://dotnet.microsoft.com/download/dotnet/10.0";
const MINIMUM_DOTNET = 10;

let client: LanguageClient | undefined;

/** Starts and stops run one after another, so there is never more than one server. */
let queue: Promise<void> = Promise.resolve();

export function activate(context: vscode.ExtensionContext): Promise<void> {
	context.subscriptions.push(
		vscode.workspace.onDidChangeConfiguration((event) => {
			if (event.affectsConfiguration("gxcode.dotnetPath")) {
				void enqueue(() => restart(context));
			}
		}),
	);

	return enqueue(() => restart(context));
}

export function deactivate(): Promise<void> {
	return enqueue(stop);
}

function enqueue(action: () => Promise<void>): Promise<void> {
	queue = queue.then(action).catch((error) => {
		void vscode.window.showErrorMessage(`GXCode: The language server failed: ${error}`);
	});
	return queue;
}

async function stop(): Promise<void> {
	const running = client;
	client = undefined;
	await running?.dispose();
}

async function restart(context: vscode.ExtensionContext): Promise<void> {
	await stop();

	const dotnet = vscode.workspace.getConfiguration("gxcode").get<string>("dotnetPath") || "dotnet";

	if (!(await hasDotnet(dotnet))) {
		// Not awaited: the notice stays open until the user reacts.
		void showDotnetNotice();
		return;
	}

	const server = context.asAbsolutePath("server/GXCompiler.LanguageServer.dll");

	client = new LanguageClient(
		"gxcode",
		"GXCode",
		{ command: dotnet, args: [server] },
		{
			documentSelector: [
				{ scheme: "file", language: "gxc" },
				{ scheme: "untitled", language: "gxc" },
			],
		},
	);
	await client.start();
}

/** Checks for a .NET runtime that can run the server. */
async function hasDotnet(dotnet: string): Promise<boolean> {
	try {
		const { stdout } = await promisify(execFile)(dotnet, ["--list-runtimes"]);
		const versions = stdout.matchAll(/^Microsoft\.NETCore\.App (\d+)\./gm);
		return [...versions].some(([, major]) => Number(major) >= MINIMUM_DOTNET);
	} catch {
		return false;
	}
}

async function showDotnetNotice(): Promise<void> {
	const download = "Download .NET";
	const settings = "Open Settings";
	const choice = await vscode.window.showWarningMessage(
		`GXCode needs .NET ${MINIMUM_DOTNET} or newer to show errors. ` +
			"If it is already installed, set its location in gxcode.dotnetPath.",
		download,
		settings,
	);

	if (choice === download) {
		await vscode.env.openExternal(vscode.Uri.parse(DOWNLOAD_URL));
	} else if (choice === settings) {
		await vscode.commands.executeCommand("workbench.action.openSettings", "gxcode.dotnetPath");
	}
}
