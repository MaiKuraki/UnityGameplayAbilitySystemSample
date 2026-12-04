using System;
using System.Threading;
using CycloneGames.InputSystem.Runtime;
using CycloneGames.UIFramework.Runtime;
using Cysharp.Threading.Tasks;
using GASSample.UI;
using UnityEngine;
using VContainer.Unity;

namespace GASSample.Gameplay
{
    /// <summary>
    /// Spawns the player for the gameplay scene and opens the HUD.
    /// </summary>
    public class GASSampleGameplayEntryPoint : IAsyncStartable
    {
        private readonly PlayerSpawner playerSpawner;
        private readonly IUIService uiService;
        private readonly InputManager inputManager;

        public GASSampleGameplayEntryPoint(
            PlayerSpawner playerSpawner,
            IUIService uiService,
            InputManager inputManager)
        {
            this.playerSpawner = playerSpawner;
            this.uiService = uiService;
            this.inputManager = inputManager;
        }

        public async UniTask StartAsync(CancellationToken cancellation)
        {
            IInputPlayer inputPlayer = inputManager.GetInputPlayer(0);
            if (inputPlayer == null)
            {
                throw new InvalidOperationException("Local player 0 is not available.");
            }

            playerSpawner.Spawn(inputPlayer);

            await uiService.OpenAsync(UIWindowName.GameplayHUD, cancellationToken: cancellation);

            // Give the camera one frame to follow the new character, or the fade-in shows empty sky.
            await UniTask.Yield();
            await ScreenFade.FadeInAsync();
        }
    }
}
