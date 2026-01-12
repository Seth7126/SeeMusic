using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200006D RID: 109
	[Serializable]
	public class XRSystemData : ScriptableObject
	{
		// Token: 0x0600072A RID: 1834 RVA: 0x000230E4 File Offset: 0x000212E4
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 54210, RefRangeEnd = 54229, XrefRangeStart = 54210, XrefRangeEnd = 54229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XRSystemData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XRSystemData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRSystemData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x00023130 File Offset: 0x00021330
		// Note: this type is marked as 'beforefieldinit'.
		static XRSystemData()
		{
			Il2CppClassPointerStore<XRSystemData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "XRSystemData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XRSystemData>.NativeClassPtr);
			XRSystemData.NativeFieldInfoPtr_shaders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRSystemData>.NativeClassPtr, "shaders");
			XRSystemData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRSystemData>.NativeClassPtr, 100664044);
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x0001D0DC File Offset: 0x0001B2DC
		public XRSystemData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x0600072D RID: 1837 RVA: 0x00023188 File Offset: 0x00021388
		// (set) Token: 0x0600072E RID: 1838 RVA: 0x000231BC File Offset: 0x000213BC
		public unsafe XRSystemData.ShaderResources shaders
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRSystemData.NativeFieldInfoPtr_shaders);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XRSystemData.ShaderResources>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRSystemData.NativeFieldInfoPtr_shaders), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040005AB RID: 1451
		private static readonly IntPtr NativeFieldInfoPtr_shaders;

		// Token: 0x040005AC RID: 1452
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200006E RID: 110
		[Serializable]
		public sealed class ShaderResources : Object
		{
			// Token: 0x0600072F RID: 1839 RVA: 0x000231E4 File Offset: 0x000213E4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ShaderResources()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XRSystemData.ShaderResources>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRSystemData.ShaderResources.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000730 RID: 1840 RVA: 0x00023230 File Offset: 0x00021430
			// Note: this type is marked as 'beforefieldinit'.
			static ShaderResources()
			{
				Il2CppClassPointerStore<XRSystemData.ShaderResources>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XRSystemData>.NativeClassPtr, "ShaderResources");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XRSystemData.ShaderResources>.NativeClassPtr);
				XRSystemData.ShaderResources.NativeFieldInfoPtr_xrOcclusionMeshPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRSystemData.ShaderResources>.NativeClassPtr, "xrOcclusionMeshPS");
				XRSystemData.ShaderResources.NativeFieldInfoPtr_xrMirrorViewPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRSystemData.ShaderResources>.NativeClassPtr, "xrMirrorViewPS");
				XRSystemData.ShaderResources.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRSystemData.ShaderResources>.NativeClassPtr, 100664045);
			}

			// Token: 0x06000731 RID: 1841 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public ShaderResources(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002A8 RID: 680
			// (get) Token: 0x06000732 RID: 1842 RVA: 0x00023298 File Offset: 0x00021498
			// (set) Token: 0x06000733 RID: 1843 RVA: 0x000232CC File Offset: 0x000214CC
			public unsafe Shader xrOcclusionMeshPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRSystemData.ShaderResources.NativeFieldInfoPtr_xrOcclusionMeshPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRSystemData.ShaderResources.NativeFieldInfoPtr_xrOcclusionMeshPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002A9 RID: 681
			// (get) Token: 0x06000734 RID: 1844 RVA: 0x000232F4 File Offset: 0x000214F4
			// (set) Token: 0x06000735 RID: 1845 RVA: 0x00023328 File Offset: 0x00021528
			public unsafe Shader xrMirrorViewPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRSystemData.ShaderResources.NativeFieldInfoPtr_xrMirrorViewPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRSystemData.ShaderResources.NativeFieldInfoPtr_xrMirrorViewPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040005AD RID: 1453
			private static readonly IntPtr NativeFieldInfoPtr_xrOcclusionMeshPS;

			// Token: 0x040005AE RID: 1454
			private static readonly IntPtr NativeFieldInfoPtr_xrMirrorViewPS;

			// Token: 0x040005AF RID: 1455
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
