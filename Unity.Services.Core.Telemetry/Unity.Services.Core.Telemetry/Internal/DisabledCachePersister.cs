using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace Unity.Services.Core.Telemetry.Internal
{
	// Token: 0x02000002 RID: 2
	public class DisabledCachePersister<TPayload> : Object
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public unsafe virtual bool CanPersist
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisabledCachePersister<TPayload>.NativeMethodInfoPtr_get_CanPersist_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020A0 File Offset: 0x000002A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168287, XrefRangeEnd = 1168301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Persist(CachedPayload<TPayload> cache)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cache);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisabledCachePersister<TPayload>.NativeMethodInfoPtr_Persist_Public_Virtual_Final_New_Void_CachedPayload_1_TPayload_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020FC File Offset: 0x000002FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168301, XrefRangeEnd = 1168315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(DisabledCachePersister<TPayload>.NativeMethodInfoPtr_TryFetch_Public_Virtual_Final_New_Boolean_byref_CachedPayload_1_TPayload_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				persistedCache = ((intPtr4 == 0) ? null : new CachedPayload(intPtr4));
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x0000217C File Offset: 0x0000037C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168315, XrefRangeEnd = 1168336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Delete()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisabledCachePersister<TPayload>.NativeMethodInfoPtr_Delete_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000021C0 File Offset: 0x000003C0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DisabledCachePersister()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DisabledCachePersister<TPayload>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisabledCachePersister<TPayload>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x0000220C File Offset: 0x0000040C
		// Note: this type is marked as 'beforefieldinit'.
		static DisabledCachePersister()
		{
			Il2CppClassPointerStore<DisabledCachePersister<TPayload>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Unity.Services.Core.Telemetry.dll", "Unity.Services.Core.Telemetry.Internal", "DisabledCachePersister`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TPayload>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DisabledCachePersister<TPayload>>.NativeClassPtr);
			DisabledCachePersister<TPayload>.NativeMethodInfoPtr_get_CanPersist_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisabledCachePersister<TPayload>>.NativeClassPtr, 100663297);
			DisabledCachePersister<TPayload>.NativeMethodInfoPtr_Persist_Public_Virtual_Final_New_Void_CachedPayload_1_TPayload_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisabledCachePersister<TPayload>>.NativeClassPtr, 100663298);
			DisabledCachePersister<TPayload>.NativeMethodInfoPtr_TryFetch_Public_Virtual_Final_New_Boolean_byref_CachedPayload_1_TPayload_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisabledCachePersister<TPayload>>.NativeClassPtr, 100663299);
			DisabledCachePersister<TPayload>.NativeMethodInfoPtr_Delete_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisabledCachePersister<TPayload>>.NativeClassPtr, 100663300);
			DisabledCachePersister<TPayload>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisabledCachePersister<TPayload>>.NativeClassPtr, 100663301);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000022DB File Offset: 0x000004DB
		public DisabledCachePersister(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeMethodInfoPtr_get_CanPersist_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeMethodInfoPtr_Persist_Public_Virtual_Final_New_Void_CachedPayload_1_TPayload_0;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeMethodInfoPtr_TryFetch_Public_Virtual_Final_New_Boolean_byref_CachedPayload_1_TPayload_0;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeMethodInfoPtr_Delete_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
