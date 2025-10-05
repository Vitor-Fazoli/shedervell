<script lang="ts">
	import { register } from '$lib/api/auth';
	import { goto } from '$app/navigation';

	let email = '';
	let username = '';
	let password = '';
	let errorMessage = '';
	let isLoading = false;

	async function handleRegister(event: Event) {
		event.preventDefault();
		errorMessage = '';
		isLoading = true;

		try {
			await register(username, email, password);
			goto('/login?registered=true');
		} catch (error) {
			if (error instanceof Error) {
				errorMessage = error.message;
			} else {
				errorMessage = 'An unexpected error occurred';
			}
		} finally {
			isLoading = false;
		}
	}
</script>

<div class="flex h-screen w-screen flex-col items-center justify-center gap-5 bg-black text-white">
	<div class="flex flex-col items-center justify-center gap-5">
		<h1 class="text-xl">No gods. No second chances, Enter if you can.</h1>

		{#if errorMessage}
			<div class="rounded bg-red-600 p-2 text-sm text-white">
				{errorMessage}
			</div>
		{/if}

		<form class="m-0 flex flex-col gap-2 p-0" on:submit={handleRegister}>
			<p class="text-xs">Email</p>
			<input
				class="border-primary h-8 border pl-2 text-white"
				type="email"
				name="email"
				required
				bind:value={email}
				disabled={isLoading}
			/>
			<p class="text-xs">Username</p>
			<input
				class="border-primary h-8 border pl-2 text-white"
				type="text"
				name="username"
				required
				bind:value={username}
				disabled={isLoading}
			/>
			<p class="text-xs">Password</p>
			<input
				class="border-primary h-8 border pl-2 text-white"
				type="password"
				name="password"
				required
				bind:value={password}
				disabled={isLoading}
				minlength="6"
			/>
			<button
				class="text-primary border-primary cursor-pointer border p-2 duration-150 hover:border-white hover:bg-white disabled:cursor-not-allowed disabled:opacity-50"
				type="submit"
				disabled={isLoading}
			>
				{isLoading ? 'Registering...' : 'Register'}
			</button>
		</form>

		<a href="/login" class="text-sm text-gray-400 hover:text-white">
			Already have an account? Login here
		</a>
	</div>
</div>
