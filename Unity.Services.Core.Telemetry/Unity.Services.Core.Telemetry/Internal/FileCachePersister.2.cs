using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Unity.Services.Core.Internal;
using Unity.Services.Core.Internal.Serialization;

namespace Unity.Services.Core.Telemetry.Internal
{
	// Token: 0x02000004 RID: 4
	public class FileCachePersister<TPayload> : FileCachePersister
	{
		// Token: 0x0600000D RID: 13 RVA: 0x00002440 File Offset: 0x00000640
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168346, XrefRangeEnd = 1168358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FileCachePersister(string fileName, IJsonSerializer serializer, CoreDiagnostics diagnostics)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileCachePersister<TPayload>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fileName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(serializer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(diagnostics);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileCachePersister<TPayload>.NativeMethodInfoPtr__ctor_Public_Void_String_IJsonSerializer_CoreDiagnostics_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000024D4 File Offset: 0x000006D4
		public unsafe string FilePath
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileCachePersister<TPayload>.NativeMethodInfoPtr_get_FilePath_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000F RID: 15 RVA: 0x00002520 File Offset: 0x00000720
		public unsafe virtual bool CanPersist
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileCachePersister<TPayload>.NativeMethodInfoPtr_get_CanPersist_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002570 File Offset: 0x00000770
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168358, XrefRangeEnd = 1168378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Persist(CachedPayload<TPayload> cache)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cache);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileCachePersister<TPayload>.NativeMethodInfoPtr_Persist_Public_Virtual_Final_New_Void_CachedPayload_1_TPayload_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000025CC File Offset: 0x000007CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168378, XrefRangeEnd = 1168398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool TryFetch(out CachedPayload<TPayload> persistedCache)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(FileCachePersister<TPayload>.NativeMethodInfoPtr_TryFetch_Public_Virtual_Final_New_Boolean_byref_CachedPayload_1_TPayload_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				persistedCache = ((intPtr4 == 0) ? null : new CachedPayload(intPtr4));
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x0000264C File Offset: 0x0000084C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168398, XrefRangeEnd = 1168413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Delete()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileCachePersister<TPayload>.NativeMethodInfoPtr_Delete_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002690 File Offset: 0x00000890
		// Note: this type is marked as 'beforefieldinit'.
		static FileCachePersister()
		{
			Il2CppClassPointerStore<FileCachePersister<TPayload>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Unity.Services.Core.Telemetry.dll", "Unity.Services.Core.Telemetry.Internal", "FileCachePersister`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TPayload>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FileCachePersister<TPayload>>.NativeClassPtr);
			FileCachePersister<TPayload>.NativeFieldInfoPtr_m_Serializer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileCachePersister<TPayload>>.NativeClassPtr, "m_Serializer");
			FileCachePersister<TPayload>.NativeFieldInfoPtr_m_Diagnostics = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileCachePersister<TPayload>>.NativeClassPtr, "m_Diagnostics");
			FileCachePersister<TPayload>.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileCachePersister<TPayload>>.NativeClassPtr, "<FilePath>k__BackingField");
			FileCachePersister<TPayload>.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileCachePersister<TPayload>>.NativeClassPtr, "<CanPersist>k__BackingField");
			FileCachePersister<TPayload>.NativeMethodInfoPtr__ctor_Public_Void_String_IJsonSerializer_CoreDiagnostics_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileCachePersister<TPayload>>.NativeClassPtr, 100663305);
			FileCachePersister<TPayload>.NativeMethodInfoPtr_get_FilePath_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileCachePersister<TPayload>>.NativeClassPtr, 100663306);
			FileCachePersister<TPayload>.NativeMethodInfoPtr_get_CanPersist_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileCachePersister<TPayload>>.NativeClassPtr, 100663307);
			FileCachePersister<TPayload>.NativeMethodInfoPtr_Persist_Public_Virtual_Final_New_Void_CachedPayload_1_TPayload_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileCachePersister<TPayload>>.NativeClassPtr, 100663308);
			FileCachePersister<TPayload>.NativeMethodInfoPtr_TryFetch_Public_Virtual_Final_New_Boolean_byref_CachedPayload_1_TPayload_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileCachePersister<TPayload>>.NativeClassPtr, 100663309);
			FileCachePersister<TPayload>.NativeMethodInfoPtr_Delete_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileCachePersister<TPayload>>.NativeClassPtr, 100663310);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000027C3 File Offset: 0x000009C3
		public FileCachePersister(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000015 RID: 21 RVA: 0x000027CC File Offset: 0x000009CC
		// (set) Token: 0x06000016 RID: 22 RVA: 0x00002800 File Offset: 0x00000A00
		public unsafe IJsonSerializer m_Serializer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileCachePersister<TPayload>.NativeFieldInfoPtr_m_Serializer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IJsonSerializer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileCachePersister<TPayload>.NativeFieldInfoPtr_m_Serializer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000017 RID: 23 RVA: 0x00002828 File Offset: 0x00000A28
		// (set) Token: 0x06000018 RID: 24 RVA: 0x0000285C File Offset: 0x00000A5C
		public unsafe CoreDiagnostics m_Diagnostics
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileCachePersister<TPayload>.NativeFieldInfoPtr_m_Diagnostics);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CoreDiagnostics>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileCachePersister<TPayload>.NativeFieldInfoPtr_m_Diagnostics), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000019 RID: 25 RVA: 0x00002884 File Offset: 0x00000A84
		// (set) Token: 0x0600001A RID: 26 RVA: 0x000028AD File Offset: 0x00000AAD
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileCachePersister<TPayload>.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileCachePersister<TPayload>.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600001B RID: 27 RVA: 0x000028D4 File Offset: 0x00000AD4
		// (set) Token: 0x0600001C RID: 28 RVA: 0x000028FC File Offset: 0x00000AFC
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileCachePersister<TPayload>.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileCachePersister<TPayload>.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeFieldInfoPtr_m_Serializer;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeFieldInfoPtr_m_Diagnostics;

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_IJsonSerializer_CoreDiagnostics_0;

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeMethodInfoPtr_get_FilePath_Public_get_String_0;

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeMethodInfoPtr_get_CanPersist_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeMethodInfoPtr_Persist_Public_Virtual_Final_New_Void_CachedPayload_1_TPayload_0;

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeMethodInfoPtr_TryFetch_Public_Virtual_Final_New_Boolean_byref_CachedPayload_1_TPayload_0;

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeMethodInfoPtr_Delete_Public_Virtual_Final_New_Void_0;
	}
}
