using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Rendering;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	// Token: 0x02000072 RID: 114
	[StructLayout(2)]
	public struct TextureHandle
	{
		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000695 RID: 1685 RVA: 0x0001F570 File Offset: 0x0001D770
		public unsafe static TextureHandle nullHandle
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 927521, XrefRangeEnd = 927525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureHandle.NativeMethodInfoPtr_get_nullHandle_Public_Static_get_TextureHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x0001F5B4 File Offset: 0x0001D7B4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 927530, RefRangeEnd = 927534, XrefRangeStart = 927525, XrefRangeEnd = 927530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextureHandle(int handle, bool shared = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shared;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureHandle.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x0001F60C File Offset: 0x0001D80C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 927534, XrefRangeEnd = 927545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator RenderTargetIdentifier(TextureHandle texture)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref texture;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureHandle.NativeMethodInfoPtr_op_Implicit_Public_Static_RenderTargetIdentifier_TextureHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x0001F660 File Offset: 0x0001D860
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 927545, XrefRangeEnd = 927558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator Texture(TextureHandle texture)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref texture;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureHandle.NativeMethodInfoPtr_op_Implicit_Public_Static_Texture_TextureHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
			}
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x0001F6BC File Offset: 0x0001D8BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 927558, XrefRangeEnd = 927571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator RenderTexture(TextureHandle texture)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref texture;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureHandle.NativeMethodInfoPtr_op_Implicit_Public_Static_RenderTexture_TextureHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr3) : null;
			}
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x0001F718 File Offset: 0x0001D918
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 927571, XrefRangeEnd = 927581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator RTHandle(TextureHandle texture)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref texture;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureHandle.NativeMethodInfoPtr_op_Implicit_Public_Static_RTHandle_TextureHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RTHandle>(intPtr3) : null;
			}
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x0001F774 File Offset: 0x0001D974
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 927585, RefRangeEnd = 927588, XrefRangeStart = 927581, XrefRangeEnd = 927585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsValid()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureHandle.NativeMethodInfoPtr_IsValid_Public_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x0001F7B8 File Offset: 0x0001D9B8
		[CallerCount(0)]
		public unsafe void SetFallBackResource(TextureHandle texture)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref texture;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureHandle.NativeMethodInfoPtr_SetFallBackResource_Public_Void_TextureHandle_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x0001F800 File Offset: 0x0001DA00
		// Note: this type is marked as 'beforefieldinit'.
		static TextureHandle()
		{
			Il2CppClassPointerStore<TextureHandle>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering.RenderGraphModule", "TextureHandle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextureHandle>.NativeClassPtr);
			TextureHandle.NativeFieldInfoPtr_s_NullHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureHandle>.NativeClassPtr, "s_NullHandle");
			TextureHandle.NativeFieldInfoPtr_handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureHandle>.NativeClassPtr, "handle");
			TextureHandle.NativeFieldInfoPtr_fallBackResource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureHandle>.NativeClassPtr, "fallBackResource");
			TextureHandle.NativeMethodInfoPtr_get_nullHandle_Public_Static_get_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureHandle>.NativeClassPtr, 100663927);
			TextureHandle.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureHandle>.NativeClassPtr, 100663928);
			TextureHandle.NativeMethodInfoPtr_op_Implicit_Public_Static_RenderTargetIdentifier_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureHandle>.NativeClassPtr, 100663929);
			TextureHandle.NativeMethodInfoPtr_op_Implicit_Public_Static_Texture_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureHandle>.NativeClassPtr, 100663930);
			TextureHandle.NativeMethodInfoPtr_op_Implicit_Public_Static_RenderTexture_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureHandle>.NativeClassPtr, 100663931);
			TextureHandle.NativeMethodInfoPtr_op_Implicit_Public_Static_RTHandle_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureHandle>.NativeClassPtr, 100663932);
			TextureHandle.NativeMethodInfoPtr_IsValid_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureHandle>.NativeClassPtr, 100663933);
			TextureHandle.NativeMethodInfoPtr_SetFallBackResource_Public_Void_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureHandle>.NativeClassPtr, 100663934);
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x0001F90C File Offset: 0x0001DB0C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TextureHandle>.NativeClassPtr, ref this));
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x0600069F RID: 1695 RVA: 0x0001F920 File Offset: 0x0001DB20
		// (set) Token: 0x060006A0 RID: 1696 RVA: 0x0001F93E File Offset: 0x0001DB3E
		public unsafe static TextureHandle s_NullHandle
		{
			get
			{
				TextureHandle textureHandle;
				IL2CPP.il2cpp_field_static_get_value(TextureHandle.NativeFieldInfoPtr_s_NullHandle, (void*)(&textureHandle));
				return textureHandle;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextureHandle.NativeFieldInfoPtr_s_NullHandle, (void*)(&value));
			}
		}

		// Token: 0x040004A6 RID: 1190
		private static readonly IntPtr NativeFieldInfoPtr_s_NullHandle;

		// Token: 0x040004A7 RID: 1191
		private static readonly IntPtr NativeFieldInfoPtr_handle;

		// Token: 0x040004A8 RID: 1192
		private static readonly IntPtr NativeFieldInfoPtr_fallBackResource;

		// Token: 0x040004A9 RID: 1193
		private static readonly IntPtr NativeMethodInfoPtr_get_nullHandle_Public_Static_get_TextureHandle_0;

		// Token: 0x040004AA RID: 1194
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_Boolean_0;

		// Token: 0x040004AB RID: 1195
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_RenderTargetIdentifier_TextureHandle_0;

		// Token: 0x040004AC RID: 1196
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Texture_TextureHandle_0;

		// Token: 0x040004AD RID: 1197
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_RenderTexture_TextureHandle_0;

		// Token: 0x040004AE RID: 1198
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_RTHandle_TextureHandle_0;

		// Token: 0x040004AF RID: 1199
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Public_Boolean_0;

		// Token: 0x040004B0 RID: 1200
		private static readonly IntPtr NativeMethodInfoPtr_SetFallBackResource_Public_Void_TextureHandle_0;

		// Token: 0x040004B1 RID: 1201
		[FieldOffset(0)]
		public ResourceHandle handle;

		// Token: 0x040004B2 RID: 1202
		[FieldOffset(8)]
		public ResourceHandle fallBackResource;
	}
}
