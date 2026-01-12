using System;
using Il2CppInterop.Runtime;

namespace UnityEngine.Rendering
{
	// Token: 0x02000C61 RID: 3169
	public class SplashScreen
	{
		// Token: 0x1700093A RID: 2362
		// (get) Token: 0x06003C6A RID: 15466 RVA: 0x000B4F29 File Offset: 0x000B3129
		public static bool isFinished
		{
			get
			{
				return SplashScreen.get_isFinishedDelegateField();
			}
		}

		// Token: 0x06003C6C RID: 15468 RVA: 0x000B4F9F File Offset: 0x000B319F
		public static void CancelSplashScreen()
		{
			SplashScreen.CancelSplashScreenDelegateField();
		}

		// Token: 0x06003C6D RID: 15469 RVA: 0x000B4FAB File Offset: 0x000B31AB
		public static void BeginSplashScreenFade()
		{
			SplashScreen.BeginSplashScreenFadeDelegateField();
		}

		// Token: 0x06003C6E RID: 15470 RVA: 0x000B4FB7 File Offset: 0x000B31B7
		public static void Begin()
		{
			SplashScreen.BeginDelegateField();
		}

		// Token: 0x06003C6F RID: 15471 RVA: 0x000B4FC4 File Offset: 0x000B31C4
		public static void Stop(SplashScreen.StopBehavior stopBehavior)
		{
			bool flag = stopBehavior == SplashScreen.StopBehavior.FadeOut;
			if (flag)
			{
				SplashScreen.BeginSplashScreenFade();
			}
			else
			{
				SplashScreen.CancelSplashScreen();
			}
		}

		// Token: 0x06003C70 RID: 15472 RVA: 0x000B4FE8 File Offset: 0x000B31E8
		public static void Draw()
		{
			SplashScreen.DrawDelegateField();
		}

		// Token: 0x06003C71 RID: 15473 RVA: 0x000B4FF4 File Offset: 0x000B31F4
		public static void SetTime(float time)
		{
			SplashScreen.SetTimeDelegateField(time);
		}

		// Token: 0x04002738 RID: 10040
		private static readonly SplashScreen.get_isFinishedDelegate get_isFinishedDelegateField = IL2CPP.ResolveICall<SplashScreen.get_isFinishedDelegate>("UnityEngine.Rendering.SplashScreen::get_isFinished");

		// Token: 0x04002739 RID: 10041
		private static readonly SplashScreen.CancelSplashScreenDelegate CancelSplashScreenDelegateField = IL2CPP.ResolveICall<SplashScreen.CancelSplashScreenDelegate>("UnityEngine.Rendering.SplashScreen::CancelSplashScreen");

		// Token: 0x0400273A RID: 10042
		private static readonly SplashScreen.BeginSplashScreenFadeDelegate BeginSplashScreenFadeDelegateField = IL2CPP.ResolveICall<SplashScreen.BeginSplashScreenFadeDelegate>("UnityEngine.Rendering.SplashScreen::BeginSplashScreenFade");

		// Token: 0x0400273B RID: 10043
		private static readonly SplashScreen.BeginDelegate BeginDelegateField = IL2CPP.ResolveICall<SplashScreen.BeginDelegate>("UnityEngine.Rendering.SplashScreen::Begin");

		// Token: 0x0400273C RID: 10044
		private static readonly SplashScreen.DrawDelegate DrawDelegateField = IL2CPP.ResolveICall<SplashScreen.DrawDelegate>("UnityEngine.Rendering.SplashScreen::Draw");

		// Token: 0x0400273D RID: 10045
		private static readonly SplashScreen.SetTimeDelegate SetTimeDelegateField = IL2CPP.ResolveICall<SplashScreen.SetTimeDelegate>("UnityEngine.Rendering.SplashScreen::SetTime");

		// Token: 0x02000C62 RID: 3170
		public enum StopBehavior
		{
			// Token: 0x0400273F RID: 10047
			StopImmediate,
			// Token: 0x04002740 RID: 10048
			FadeOut
		}

		// Token: 0x02000C63 RID: 3171
		// (Invoke) Token: 0x06003C73 RID: 15475
		private delegate bool get_isFinishedDelegate();

		// Token: 0x02000C64 RID: 3172
		// (Invoke) Token: 0x06003C75 RID: 15477
		private delegate void CancelSplashScreenDelegate();

		// Token: 0x02000C65 RID: 3173
		// (Invoke) Token: 0x06003C77 RID: 15479
		private delegate void BeginSplashScreenFadeDelegate();

		// Token: 0x02000C66 RID: 3174
		// (Invoke) Token: 0x06003C79 RID: 15481
		private delegate void BeginDelegate();

		// Token: 0x02000C67 RID: 3175
		// (Invoke) Token: 0x06003C7B RID: 15483
		private delegate void DrawDelegate();

		// Token: 0x02000C68 RID: 3176
		// (Invoke) Token: 0x06003C7D RID: 15485
		private delegate void SetTimeDelegate(float time);
	}
}
