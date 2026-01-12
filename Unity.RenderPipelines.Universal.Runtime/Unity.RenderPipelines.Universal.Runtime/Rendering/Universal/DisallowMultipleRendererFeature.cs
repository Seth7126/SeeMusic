using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200012C RID: 300
	public class DisallowMultipleRendererFeature : Attribute
	{
		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x06001120 RID: 4384 RVA: 0x0004DDD8 File Offset: 0x0004BFD8
		// (set) Token: 0x0600111F RID: 4383 RVA: 0x0004DD7C File Offset: 0x0004BF7C
		public unsafe string customTitle
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisallowMultipleRendererFeature.NativeMethodInfoPtr_get_customTitle_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisallowMultipleRendererFeature.NativeMethodInfoPtr_set_customTitle_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001121 RID: 4385 RVA: 0x0004DE24 File Offset: 0x0004C024
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 492325, RefRangeEnd = 492345, XrefRangeStart = 492325, XrefRangeEnd = 492345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DisallowMultipleRendererFeature(string customTitle = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DisallowMultipleRendererFeature>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(customTitle);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisallowMultipleRendererFeature.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001122 RID: 4386 RVA: 0x0004DE88 File Offset: 0x0004C088
		// Note: this type is marked as 'beforefieldinit'.
		static DisallowMultipleRendererFeature()
		{
			Il2CppClassPointerStore<DisallowMultipleRendererFeature>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "DisallowMultipleRendererFeature");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DisallowMultipleRendererFeature>.NativeClassPtr);
			DisallowMultipleRendererFeature.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisallowMultipleRendererFeature>.NativeClassPtr, "<customTitle>k__BackingField");
			DisallowMultipleRendererFeature.NativeMethodInfoPtr_set_customTitle_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisallowMultipleRendererFeature>.NativeClassPtr, 100664938);
			DisallowMultipleRendererFeature.NativeMethodInfoPtr_get_customTitle_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisallowMultipleRendererFeature>.NativeClassPtr, 100664939);
			DisallowMultipleRendererFeature.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisallowMultipleRendererFeature>.NativeClassPtr, 100664940);
		}

		// Token: 0x06001123 RID: 4387 RVA: 0x0004DF08 File Offset: 0x0004C108
		public DisallowMultipleRendererFeature(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x06001124 RID: 4388 RVA: 0x0004DF14 File Offset: 0x0004C114
		// (set) Token: 0x06001125 RID: 4389 RVA: 0x0004DF3D File Offset: 0x0004C13D
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisallowMultipleRendererFeature.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisallowMultipleRendererFeature.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000C49 RID: 3145
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04000C4A RID: 3146
		private static readonly IntPtr NativeMethodInfoPtr_set_customTitle_Private_set_Void_String_0;

		// Token: 0x04000C4B RID: 3147
		private static readonly IntPtr NativeMethodInfoPtr_get_customTitle_Public_get_String_0;

		// Token: 0x04000C4C RID: 3148
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
	}
}
