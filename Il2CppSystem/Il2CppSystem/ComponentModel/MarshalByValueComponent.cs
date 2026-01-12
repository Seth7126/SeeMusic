using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x020002C0 RID: 704
	public class MarshalByValueComponent : Object
	{
		// Token: 0x060028D9 RID: 10457 RVA: 0x000CBB38 File Offset: 0x000C9D38
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MarshalByValueComponent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MarshalByValueComponent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MarshalByValueComponent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060028DA RID: 10458 RVA: 0x000CBB84 File Offset: 0x000C9D84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 609429, XrefRangeEnd = 609432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MarshalByValueComponent.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000CC9 RID: 3273
		// (get) Token: 0x060028DB RID: 10459 RVA: 0x000CBBD4 File Offset: 0x000C9DD4
		public unsafe virtual ISite Site
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MarshalByValueComponent.NativeMethodInfoPtr_get_Site_Public_Virtual_New_get_ISite_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISite>(intPtr3) : null;
			}
		}

		// Token: 0x060028DC RID: 10460 RVA: 0x000CBC38 File Offset: 0x000C9E38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 609432, XrefRangeEnd = 609436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MarshalByValueComponent.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060028DD RID: 10461 RVA: 0x000CBC7C File Offset: 0x000C9E7C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 609459, RefRangeEnd = 609460, XrefRangeStart = 609436, XrefRangeEnd = 609459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MarshalByValueComponent.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060028DE RID: 10462 RVA: 0x000CBCDC File Offset: 0x000C9EDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 609460, XrefRangeEnd = 609463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object GetService(Type service)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(service);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MarshalByValueComponent.NativeMethodInfoPtr_GetService_Public_Virtual_New_Object_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060028DF RID: 10463 RVA: 0x000CBD54 File Offset: 0x000C9F54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 609463, XrefRangeEnd = 609473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MarshalByValueComponent.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060028E0 RID: 10464 RVA: 0x000CBDAC File Offset: 0x000C9FAC
		// Note: this type is marked as 'beforefieldinit'.
		static MarshalByValueComponent()
		{
			Il2CppClassPointerStore<MarshalByValueComponent>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "MarshalByValueComponent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MarshalByValueComponent>.NativeClassPtr);
			MarshalByValueComponent.NativeFieldInfoPtr_s_eventDisposed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MarshalByValueComponent>.NativeClassPtr, "s_eventDisposed");
			MarshalByValueComponent.NativeFieldInfoPtr__site = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MarshalByValueComponent>.NativeClassPtr, "_site");
			MarshalByValueComponent.NativeFieldInfoPtr__events = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MarshalByValueComponent>.NativeClassPtr, "_events");
			MarshalByValueComponent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarshalByValueComponent>.NativeClassPtr, 100668165);
			MarshalByValueComponent.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarshalByValueComponent>.NativeClassPtr, 100668166);
			MarshalByValueComponent.NativeMethodInfoPtr_get_Site_Public_Virtual_New_get_ISite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarshalByValueComponent>.NativeClassPtr, 100668167);
			MarshalByValueComponent.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarshalByValueComponent>.NativeClassPtr, 100668168);
			MarshalByValueComponent.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarshalByValueComponent>.NativeClassPtr, 100668169);
			MarshalByValueComponent.NativeMethodInfoPtr_GetService_Public_Virtual_New_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarshalByValueComponent>.NativeClassPtr, 100668170);
			MarshalByValueComponent.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarshalByValueComponent>.NativeClassPtr, 100668171);
		}

		// Token: 0x060028E1 RID: 10465 RVA: 0x0000257C File Offset: 0x0000077C
		public MarshalByValueComponent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000CC6 RID: 3270
		// (get) Token: 0x060028E2 RID: 10466 RVA: 0x000CBEA4 File Offset: 0x000CA0A4
		// (set) Token: 0x060028E3 RID: 10467 RVA: 0x000CBECF File Offset: 0x000CA0CF
		public unsafe static Object s_eventDisposed
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MarshalByValueComponent.NativeFieldInfoPtr_s_eventDisposed, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MarshalByValueComponent.NativeFieldInfoPtr_s_eventDisposed, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CC7 RID: 3271
		// (get) Token: 0x060028E4 RID: 10468 RVA: 0x000CBEE4 File Offset: 0x000CA0E4
		// (set) Token: 0x060028E5 RID: 10469 RVA: 0x000CBF18 File Offset: 0x000CA118
		public unsafe ISite _site
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarshalByValueComponent.NativeFieldInfoPtr__site);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ISite>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarshalByValueComponent.NativeFieldInfoPtr__site), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CC8 RID: 3272
		// (get) Token: 0x060028E6 RID: 10470 RVA: 0x000CBF40 File Offset: 0x000CA140
		// (set) Token: 0x060028E7 RID: 10471 RVA: 0x000CBF74 File Offset: 0x000CA174
		public unsafe EventHandlerList _events
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarshalByValueComponent.NativeFieldInfoPtr__events);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventHandlerList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarshalByValueComponent.NativeFieldInfoPtr__events), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002044 RID: 8260
		private static readonly IntPtr NativeFieldInfoPtr_s_eventDisposed;

		// Token: 0x04002045 RID: 8261
		private static readonly IntPtr NativeFieldInfoPtr__site;

		// Token: 0x04002046 RID: 8262
		private static readonly IntPtr NativeFieldInfoPtr__events;

		// Token: 0x04002047 RID: 8263
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04002048 RID: 8264
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x04002049 RID: 8265
		private static readonly IntPtr NativeMethodInfoPtr_get_Site_Public_Virtual_New_get_ISite_0;

		// Token: 0x0400204A RID: 8266
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400204B RID: 8267
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0;

		// Token: 0x0400204C RID: 8268
		private static readonly IntPtr NativeMethodInfoPtr_GetService_Public_Virtual_New_Object_Type_0;

		// Token: 0x0400204D RID: 8269
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
