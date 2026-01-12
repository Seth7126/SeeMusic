using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200004C RID: 76
	public class CompositeShadowCaster2D : ShadowCasterGroup2D
	{
		// Token: 0x060004FA RID: 1274 RVA: 0x00019994 File Offset: 0x00017B94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725115, XrefRangeEnd = 725116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompositeShadowCaster2D.NativeMethodInfoPtr_OnEnable_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x000199D8 File Offset: 0x00017BD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725116, XrefRangeEnd = 725117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompositeShadowCaster2D.NativeMethodInfoPtr_OnDisable_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x00019A1C File Offset: 0x00017C1C
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 105474, RefRangeEnd = 105482, XrefRangeStart = 105474, XrefRangeEnd = 105482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CompositeShadowCaster2D()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CompositeShadowCaster2D>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompositeShadowCaster2D.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x00019A68 File Offset: 0x00017C68
		// Note: this type is marked as 'beforefieldinit'.
		static CompositeShadowCaster2D()
		{
			Il2CppClassPointerStore<CompositeShadowCaster2D>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "CompositeShadowCaster2D");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CompositeShadowCaster2D>.NativeClassPtr);
			CompositeShadowCaster2D.NativeMethodInfoPtr_OnEnable_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompositeShadowCaster2D>.NativeClassPtr, 100663835);
			CompositeShadowCaster2D.NativeMethodInfoPtr_OnDisable_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompositeShadowCaster2D>.NativeClassPtr, 100663836);
			CompositeShadowCaster2D.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompositeShadowCaster2D>.NativeClassPtr, 100663837);
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x00019AD4 File Offset: 0x00017CD4
		public CompositeShadowCaster2D(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040003EA RID: 1002
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Protected_Void_0;

		// Token: 0x040003EB RID: 1003
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Protected_Void_0;

		// Token: 0x040003EC RID: 1004
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
