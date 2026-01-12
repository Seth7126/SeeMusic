using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.VirtualTexturing
{
	// Token: 0x02000006 RID: 6
	public static class EditorHelpers
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000C RID: 12 RVA: 0x000020C1 File Offset: 0x000002C1
		public static int tileSize
		{
			get
			{
				return EditorHelpers.get_tileSizeDelegateField();
			}
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000020FC File Offset: 0x000002FC
		public unsafe static bool ValidateTextureStack(Il2CppReferenceArray<Texture> textures, out string errorMessage)
		{
			EditorHelpers.ValidateTextureStackDelegate validateTextureStackDelegateField = EditorHelpers.ValidateTextureStackDelegateField;
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(textures);
			IntPtr intPtr2 = IL2CPP.ManagedStringToIl2Cpp(errorMessage);
			return validateTextureStackDelegateField(intPtr, &intPtr2);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002130 File Offset: 0x00000330
		public static Il2CppStructArray<GraphicsFormat> QuerySupportedFormats()
		{
			IntPtr intPtr = EditorHelpers.QuerySupportedFormatsDelegateField();
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<GraphicsFormat>>(intPtr2) : null;
		}

		// Token: 0x04000004 RID: 4
		private static readonly EditorHelpers.get_tileSizeDelegate get_tileSizeDelegateField = IL2CPP.ResolveICall<EditorHelpers.get_tileSizeDelegate>("UnityEngine.Rendering.VirtualTexturing.EditorHelpers::get_tileSize");

		// Token: 0x04000005 RID: 5
		private static readonly EditorHelpers.ValidateTextureStackDelegate ValidateTextureStackDelegateField = IL2CPP.ResolveICall<EditorHelpers.ValidateTextureStackDelegate>("UnityEngine.Rendering.VirtualTexturing.EditorHelpers::ValidateTextureStack");

		// Token: 0x04000006 RID: 6
		private static readonly EditorHelpers.QuerySupportedFormatsDelegate QuerySupportedFormatsDelegateField = IL2CPP.ResolveICall<EditorHelpers.QuerySupportedFormatsDelegate>("UnityEngine.Rendering.VirtualTexturing.EditorHelpers::QuerySupportedFormats");

		// Token: 0x02000007 RID: 7
		// (Invoke) Token: 0x06000011 RID: 17
		private delegate int get_tileSizeDelegate();

		// Token: 0x02000008 RID: 8
		// (Invoke) Token: 0x06000013 RID: 19
		private delegate bool ValidateTextureStackDelegate(IntPtr textures, [Out] IntPtr errorMessage);

		// Token: 0x02000009 RID: 9
		// (Invoke) Token: 0x06000015 RID: 21
		private delegate IntPtr QuerySupportedFormatsDelegate();
	}
}
