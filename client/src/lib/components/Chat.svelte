<script>
	import { onMount } from 'svelte';
	import * as signalR from '@microsoft/signalr';

	let connection;
	let messages = [];
	export let user = 'Player_' + Math.floor(Math.random() * 1000);
	let input = '';

	onMount(async () => {
		connection = new signalR.HubConnectionBuilder()
			.withUrl('http://localhost:5000/chatHub')
			.configureLogging(signalR.LogLevel.Information)
			.build();

		connection.on('ReceiveMessage', (user, message) => {
			messages = [...messages, { user, message }];
		});

		await connection.start();
		console.log('Conectado ao chat!');
	});

	async function sendMessage() {
		if (input.trim() !== '') {
			await connection.invoke('SendMessage', user, input);
			input = '';
		}
	}
</script>

<div class="w-3xs h-60 p-2">
	<div class=" h-40 w-full overflow-y-scroll text-white">
		{#each messages as { user, message }}
			<p><strong>{user}:</strong> {message}</p>
		{/each}
	</div>
	<div class="flex gap-2">
		<input
			class="border-primary w-full border text-xs text-white"
			bind:value={input}
			on:keydown={(e) => e.key === 'Enter' && sendMessage()}
		/>
		<button
			class="bg-primary p-1 text-white hover:cursor-pointer hover:bg-white hover:text-black"
			on:click={sendMessage}>Enviar</button
		>
	</div>
</div>
