using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Unity.Profiling;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x0200032B RID: 811
	public class VectorImageManager : Object
	{
		// Token: 0x17000D66 RID: 3430
		// (get) Token: 0x06002AC9 RID: 10953 RVA: 0x000C8ACC File Offset: 0x000C6CCC
		public unsafe Texture2D atlas
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 668046, RefRangeEnd = 668048, XrefRangeStart = 668045, XrefRangeEnd = 668046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VectorImageManager.NativeMethodInfoPtr_get_atlas_Public_get_Texture2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
			}
		}

		// Token: 0x06002ACA RID: 10954 RVA: 0x000C8B24 File Offset: 0x000C6D24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 668142, RefRangeEnd = 668143, XrefRangeStart = 668048, XrefRangeEnd = 668142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VectorImageManager(AtlasBase atlas)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VectorImageManager>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(atlas);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VectorImageManager.NativeMethodInfoPtr__ctor_Public_Void_AtlasBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000D67 RID: 3431
		// (get) Token: 0x06002ACB RID: 10955 RVA: 0x000C8B88 File Offset: 0x000C6D88
		// (set) Token: 0x06002ACC RID: 10956 RVA: 0x000C8BD8 File Offset: 0x000C6DD8
		public unsafe bool disposed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VectorImageManager.NativeMethodInfoPtr_get_disposed_Protected_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VectorImageManager.NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002ACD RID: 10957 RVA: 0x000C8C2C File Offset: 0x000C6E2C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 668147, RefRangeEnd = 668148, XrefRangeStart = 668143, XrefRangeEnd = 668147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VectorImageManager.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002ACE RID: 10958 RVA: 0x000C8C70 File Offset: 0x000C6E70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 668148, XrefRangeEnd = 668165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VectorImageManager.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002ACF RID: 10959 RVA: 0x000C8CD0 File Offset: 0x000C6ED0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 668167, RefRangeEnd = 668168, XrefRangeStart = 668165, XrefRangeEnd = 668167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Commit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VectorImageManager.NativeMethodInfoPtr_Commit_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002AD0 RID: 10960 RVA: 0x000C8D14 File Offset: 0x000C6F14
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 668179, RefRangeEnd = 668180, XrefRangeStart = 668168, XrefRangeEnd = 668179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GradientRemap AddUser(VectorImage vi, VisualElement context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(vi);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VectorImageManager.NativeMethodInfoPtr_AddUser_Public_GradientRemap_VectorImage_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GradientRemap>(intPtr3) : null;
		}

		// Token: 0x06002AD1 RID: 10961 RVA: 0x000C8D9C File Offset: 0x000C6F9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 668222, RefRangeEnd = 668223, XrefRangeStart = 668180, XrefRangeEnd = 668222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VectorImageRenderInfo Register(VectorImage vi, VisualElement context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(vi);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VectorImageManager.NativeMethodInfoPtr_Register_Private_VectorImageRenderInfo_VectorImage_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<VectorImageRenderInfo>(intPtr3) : null;
		}

		// Token: 0x06002AD2 RID: 10962 RVA: 0x000C8E24 File Offset: 0x000C7024
		// Note: this type is marked as 'beforefieldinit'.
		static VectorImageManager()
		{
			Il2CppClassPointerStore<VectorImageManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR", "VectorImageManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VectorImageManager>.NativeClassPtr);
			VectorImageManager.NativeFieldInfoPtr_instances = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VectorImageManager>.NativeClassPtr, "instances");
			VectorImageManager.NativeFieldInfoPtr_s_MarkerRegister = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VectorImageManager>.NativeClassPtr, "s_MarkerRegister");
			VectorImageManager.NativeFieldInfoPtr_s_MarkerUnregister = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VectorImageManager>.NativeClassPtr, "s_MarkerUnregister");
			VectorImageManager.NativeFieldInfoPtr_m_Atlas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VectorImageManager>.NativeClassPtr, "m_Atlas");
			VectorImageManager.NativeFieldInfoPtr_m_Registered = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VectorImageManager>.NativeClassPtr, "m_Registered");
			VectorImageManager.NativeFieldInfoPtr_m_RenderInfoPool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VectorImageManager>.NativeClassPtr, "m_RenderInfoPool");
			VectorImageManager.NativeFieldInfoPtr_m_GradientRemapPool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VectorImageManager>.NativeClassPtr, "m_GradientRemapPool");
			VectorImageManager.NativeFieldInfoPtr_m_GradientSettingsAtlas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VectorImageManager>.NativeClassPtr, "m_GradientSettingsAtlas");
			VectorImageManager.NativeFieldInfoPtr_m_LoggedExhaustedSettingsAtlas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VectorImageManager>.NativeClassPtr, "m_LoggedExhaustedSettingsAtlas");
			VectorImageManager.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VectorImageManager>.NativeClassPtr, "<disposed>k__BackingField");
			VectorImageManager.NativeMethodInfoPtr_get_atlas_Public_get_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VectorImageManager>.NativeClassPtr, 100668166);
			VectorImageManager.NativeMethodInfoPtr__ctor_Public_Void_AtlasBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VectorImageManager>.NativeClassPtr, 100668167);
			VectorImageManager.NativeMethodInfoPtr_get_disposed_Protected_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VectorImageManager>.NativeClassPtr, 100668168);
			VectorImageManager.NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VectorImageManager>.NativeClassPtr, 100668169);
			VectorImageManager.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VectorImageManager>.NativeClassPtr, 100668170);
			VectorImageManager.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VectorImageManager>.NativeClassPtr, 100668171);
			VectorImageManager.NativeMethodInfoPtr_Commit_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VectorImageManager>.NativeClassPtr, 100668172);
			VectorImageManager.NativeMethodInfoPtr_AddUser_Public_GradientRemap_VectorImage_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VectorImageManager>.NativeClassPtr, 100668173);
			VectorImageManager.NativeMethodInfoPtr_Register_Private_VectorImageRenderInfo_VectorImage_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VectorImageManager>.NativeClassPtr, 100668174);
		}

		// Token: 0x06002AD3 RID: 10963 RVA: 0x000022B4 File Offset: 0x000004B4
		public VectorImageManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D5C RID: 3420
		// (get) Token: 0x06002AD4 RID: 10964 RVA: 0x000C8FD0 File Offset: 0x000C71D0
		// (set) Token: 0x06002AD5 RID: 10965 RVA: 0x000C8FFB File Offset: 0x000C71FB
		public unsafe static List<VectorImageManager> instances
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VectorImageManager.NativeFieldInfoPtr_instances, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<VectorImageManager>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VectorImageManager.NativeFieldInfoPtr_instances, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D5D RID: 3421
		// (get) Token: 0x06002AD6 RID: 10966 RVA: 0x000C9010 File Offset: 0x000C7210
		// (set) Token: 0x06002AD7 RID: 10967 RVA: 0x000C902E File Offset: 0x000C722E
		public unsafe static ProfilerMarker s_MarkerRegister
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(VectorImageManager.NativeFieldInfoPtr_s_MarkerRegister, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VectorImageManager.NativeFieldInfoPtr_s_MarkerRegister, (void*)(&value));
			}
		}

		// Token: 0x17000D5E RID: 3422
		// (get) Token: 0x06002AD8 RID: 10968 RVA: 0x000C9040 File Offset: 0x000C7240
		// (set) Token: 0x06002AD9 RID: 10969 RVA: 0x000C905E File Offset: 0x000C725E
		public unsafe static ProfilerMarker s_MarkerUnregister
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(VectorImageManager.NativeFieldInfoPtr_s_MarkerUnregister, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VectorImageManager.NativeFieldInfoPtr_s_MarkerUnregister, (void*)(&value));
			}
		}

		// Token: 0x17000D5F RID: 3423
		// (get) Token: 0x06002ADA RID: 10970 RVA: 0x000C9070 File Offset: 0x000C7270
		// (set) Token: 0x06002ADB RID: 10971 RVA: 0x000C90A4 File Offset: 0x000C72A4
		public unsafe AtlasBase m_Atlas
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VectorImageManager.NativeFieldInfoPtr_m_Atlas);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AtlasBase>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VectorImageManager.NativeFieldInfoPtr_m_Atlas), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D60 RID: 3424
		// (get) Token: 0x06002ADC RID: 10972 RVA: 0x000C90CC File Offset: 0x000C72CC
		// (set) Token: 0x06002ADD RID: 10973 RVA: 0x000C9100 File Offset: 0x000C7300
		public unsafe Dictionary<VectorImage, VectorImageRenderInfo> m_Registered
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VectorImageManager.NativeFieldInfoPtr_m_Registered);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<VectorImage, VectorImageRenderInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VectorImageManager.NativeFieldInfoPtr_m_Registered), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D61 RID: 3425
		// (get) Token: 0x06002ADE RID: 10974 RVA: 0x000C9128 File Offset: 0x000C7328
		// (set) Token: 0x06002ADF RID: 10975 RVA: 0x000C915C File Offset: 0x000C735C
		public unsafe VectorImageRenderInfoPool m_RenderInfoPool
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VectorImageManager.NativeFieldInfoPtr_m_RenderInfoPool);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VectorImageRenderInfoPool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VectorImageManager.NativeFieldInfoPtr_m_RenderInfoPool), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D62 RID: 3426
		// (get) Token: 0x06002AE0 RID: 10976 RVA: 0x000C9184 File Offset: 0x000C7384
		// (set) Token: 0x06002AE1 RID: 10977 RVA: 0x000C91B8 File Offset: 0x000C73B8
		public unsafe GradientRemapPool m_GradientRemapPool
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VectorImageManager.NativeFieldInfoPtr_m_GradientRemapPool);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GradientRemapPool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VectorImageManager.NativeFieldInfoPtr_m_GradientRemapPool), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D63 RID: 3427
		// (get) Token: 0x06002AE2 RID: 10978 RVA: 0x000C91E0 File Offset: 0x000C73E0
		// (set) Token: 0x06002AE3 RID: 10979 RVA: 0x000C9214 File Offset: 0x000C7414
		public unsafe GradientSettingsAtlas m_GradientSettingsAtlas
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VectorImageManager.NativeFieldInfoPtr_m_GradientSettingsAtlas);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GradientSettingsAtlas>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VectorImageManager.NativeFieldInfoPtr_m_GradientSettingsAtlas), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D64 RID: 3428
		// (get) Token: 0x06002AE4 RID: 10980 RVA: 0x000C923C File Offset: 0x000C743C
		// (set) Token: 0x06002AE5 RID: 10981 RVA: 0x000C9264 File Offset: 0x000C7464
		public unsafe bool m_LoggedExhaustedSettingsAtlas
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VectorImageManager.NativeFieldInfoPtr_m_LoggedExhaustedSettingsAtlas);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VectorImageManager.NativeFieldInfoPtr_m_LoggedExhaustedSettingsAtlas)) = value;
			}
		}

		// Token: 0x17000D65 RID: 3429
		// (get) Token: 0x06002AE6 RID: 10982 RVA: 0x000C9288 File Offset: 0x000C7488
		// (set) Token: 0x06002AE7 RID: 10983 RVA: 0x000C92B0 File Offset: 0x000C74B0
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VectorImageManager.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VectorImageManager.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x06002AE8 RID: 10984 RVA: 0x000C92D4 File Offset: 0x000C74D4
		public void Reset()
		{
			bool disposed = this.disposed;
			if (disposed)
			{
				DisposeHelper.NotifyDisposedUsed(this);
			}
			else
			{
				this.m_Registered.Clear();
				this.m_RenderInfoPool.Clear();
				this.m_GradientRemapPool.Clear();
				this.m_GradientSettingsAtlas.Reset();
			}
		}

		// Token: 0x06002AE9 RID: 10985 RVA: 0x00003789 File Offset: 0x00001989
		public void RemoveUser(VectorImage vi)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002AEA RID: 10986 RVA: 0x00003789 File Offset: 0x00001989
		public void Unregister(VectorImage vi, VectorImageRenderInfo renderInfo)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x04001DDB RID: 7643
		private static readonly IntPtr NativeFieldInfoPtr_instances;

		// Token: 0x04001DDC RID: 7644
		private static readonly IntPtr NativeFieldInfoPtr_s_MarkerRegister;

		// Token: 0x04001DDD RID: 7645
		private static readonly IntPtr NativeFieldInfoPtr_s_MarkerUnregister;

		// Token: 0x04001DDE RID: 7646
		private static readonly IntPtr NativeFieldInfoPtr_m_Atlas;

		// Token: 0x04001DDF RID: 7647
		private static readonly IntPtr NativeFieldInfoPtr_m_Registered;

		// Token: 0x04001DE0 RID: 7648
		private static readonly IntPtr NativeFieldInfoPtr_m_RenderInfoPool;

		// Token: 0x04001DE1 RID: 7649
		private static readonly IntPtr NativeFieldInfoPtr_m_GradientRemapPool;

		// Token: 0x04001DE2 RID: 7650
		private static readonly IntPtr NativeFieldInfoPtr_m_GradientSettingsAtlas;

		// Token: 0x04001DE3 RID: 7651
		private static readonly IntPtr NativeFieldInfoPtr_m_LoggedExhaustedSettingsAtlas;

		// Token: 0x04001DE4 RID: 7652
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04001DE5 RID: 7653
		private static readonly IntPtr NativeMethodInfoPtr_get_atlas_Public_get_Texture2D_0;

		// Token: 0x04001DE6 RID: 7654
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AtlasBase_0;

		// Token: 0x04001DE7 RID: 7655
		private static readonly IntPtr NativeMethodInfoPtr_get_disposed_Protected_get_Boolean_0;

		// Token: 0x04001DE8 RID: 7656
		private static readonly IntPtr NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0;

		// Token: 0x04001DE9 RID: 7657
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04001DEA RID: 7658
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0;

		// Token: 0x04001DEB RID: 7659
		private static readonly IntPtr NativeMethodInfoPtr_Commit_Public_Void_0;

		// Token: 0x04001DEC RID: 7660
		private static readonly IntPtr NativeMethodInfoPtr_AddUser_Public_GradientRemap_VectorImage_VisualElement_0;

		// Token: 0x04001DED RID: 7661
		private static readonly IntPtr NativeMethodInfoPtr_Register_Private_VectorImageRenderInfo_VectorImage_VisualElement_0;
	}
}
