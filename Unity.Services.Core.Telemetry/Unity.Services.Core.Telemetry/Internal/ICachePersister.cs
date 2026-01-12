using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace Unity.Services.Core.Telemetry.Internal
{
	// Token: 0x02000005 RID: 5
	public class ICachePersister<TPayload> : Il2CppObjectBase
	{
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600001D RID: 29 RVA: 0x00002920 File Offset: 0x00000B20
		public unsafe virtual bool CanPersist
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICachePersister<TPayload>.NativeMethodInfoPtr_get_CanPersist_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600001E RID: 30 RVA: 0x0000297C File Offset: 0x00000B7C
		[CallerCount(0)]
		public unsafe virtual void Persist(CachedPayload<TPayload> cache)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cache);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICachePersister<TPayload>.NativeMethodInfoPtr_Persist_Public_Abstract_Virtual_New_Void_CachedPayload_1_TPayload_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000029E0 File Offset: 0x00000BE0
		[CallerCount(0)]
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
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICachePersister<TPayload>.NativeMethodInfoPtr_TryFetch_Public_Abstract_Virtual_New_Boolean_byref_CachedPayload_1_TPayload_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				persistedCache = ((intPtr4 == 0) ? null : new CachedPayload(intPtr4));
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002A6C File Offset: 0x00000C6C
		[CallerCount(0)]
		public unsafe virtual void Delete()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICachePersister<TPayload>.NativeMethodInfoPtr_Delete_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002ABC File Offset: 0x00000CBC
		// Note: this type is marked as 'beforefieldinit'.
		static ICachePersister()
		{
			Il2CppClassPointerStore<ICachePersister<TPayload>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Unity.Services.Core.Telemetry.dll", "Unity.Services.Core.Telemetry.Internal", "ICachePersister`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TPayload>.NativeClassPtr)) })).TypeHandle.value);
			ICachePersister<TPayload>.NativeMethodInfoPtr_get_CanPersist_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICachePersister<TPayload>>.NativeClassPtr, 100663311);
			ICachePersister<TPayload>.NativeMethodInfoPtr_Persist_Public_Abstract_Virtual_New_Void_CachedPayload_1_TPayload_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICachePersister<TPayload>>.NativeClassPtr, 100663312);
			ICachePersister<TPayload>.NativeMethodInfoPtr_TryFetch_Public_Abstract_Virtual_New_Boolean_byref_CachedPayload_1_TPayload_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICachePersister<TPayload>>.NativeClassPtr, 100663313);
			ICachePersister<TPayload>.NativeMethodInfoPtr_Delete_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICachePersister<TPayload>>.NativeClassPtr, 100663314);
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002B6D File Offset: 0x00000D6D
		public ICachePersister(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeMethodInfoPtr_get_CanPersist_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeMethodInfoPtr_Persist_Public_Abstract_Virtual_New_Void_CachedPayload_1_TPayload_0;

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeMethodInfoPtr_TryFetch_Public_Abstract_Virtual_New_Boolean_byref_CachedPayload_1_TPayload_0;

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeMethodInfoPtr_Delete_Public_Abstract_Virtual_New_Void_0;
	}
}
