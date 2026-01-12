using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace VideoKit.Recorders.Inputs
{
	// Token: 0x0200007D RID: 125
	public class ITextureInput : Il2CppObjectBase
	{
		// Token: 0x060005FB RID: 1531 RVA: 0x0001D0FC File Offset: 0x0001B2FC
		[CallerCount(0)]
		public unsafe virtual void CommitFrame(Texture source, RenderTexture destination)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destination);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextureInput.NativeMethodInfoPtr_CommitFrame_Public_Abstract_Virtual_New_Void_Texture_RenderTexture_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x0001D178 File Offset: 0x0001B378
		// Note: this type is marked as 'beforefieldinit'.
		static ITextureInput()
		{
			Il2CppClassPointerStore<ITextureInput>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Recorders.Inputs", "ITextureInput");
			ITextureInput.NativeMethodInfoPtr_CommitFrame_Public_Abstract_Virtual_New_Void_Texture_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextureInput>.NativeClassPtr, 100663885);
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x0001D1A7 File Offset: 0x0001B3A7
		public ITextureInput(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400045A RID: 1114
		private static readonly IntPtr NativeMethodInfoPtr_CommitFrame_Public_Abstract_Virtual_New_Void_Texture_RenderTexture_0;
	}
}
