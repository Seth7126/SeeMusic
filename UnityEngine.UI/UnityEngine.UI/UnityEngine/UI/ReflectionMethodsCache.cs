using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UI
{
	// Token: 0x0200007C RID: 124
	public class ReflectionMethodsCache : Object
	{
		// Token: 0x06000907 RID: 2311 RVA: 0x0002EC28 File Offset: 0x0002CE28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1003726, RefRangeEnd = 1003727, XrefRangeStart = 1003501, XrefRangeEnd = 1003726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReflectionMethodsCache()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReflectionMethodsCache>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionMethodsCache.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000908 RID: 2312 RVA: 0x0002EC74 File Offset: 0x0002CE74
		public unsafe static ReflectionMethodsCache Singleton
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 1003735, RefRangeEnd = 1003747, XrefRangeStart = 1003727, XrefRangeEnd = 1003735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionMethodsCache.NativeMethodInfoPtr_get_Singleton_Public_Static_get_ReflectionMethodsCache_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReflectionMethodsCache>(intPtr3) : null;
			}
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x0002ECBC File Offset: 0x0002CEBC
		// Note: this type is marked as 'beforefieldinit'.
		static ReflectionMethodsCache()
		{
			Il2CppClassPointerStore<ReflectionMethodsCache>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.UI", "ReflectionMethodsCache");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReflectionMethodsCache>.NativeClassPtr);
			ReflectionMethodsCache.NativeFieldInfoPtr_raycast3D = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionMethodsCache>.NativeClassPtr, "raycast3D");
			ReflectionMethodsCache.NativeFieldInfoPtr_raycast3DAll = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionMethodsCache>.NativeClassPtr, "raycast3DAll");
			ReflectionMethodsCache.NativeFieldInfoPtr_getRaycastNonAlloc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionMethodsCache>.NativeClassPtr, "getRaycastNonAlloc");
			ReflectionMethodsCache.NativeFieldInfoPtr_raycast2D = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionMethodsCache>.NativeClassPtr, "raycast2D");
			ReflectionMethodsCache.NativeFieldInfoPtr_getRayIntersectionAll = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionMethodsCache>.NativeClassPtr, "getRayIntersectionAll");
			ReflectionMethodsCache.NativeFieldInfoPtr_getRayIntersectionAllNonAlloc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionMethodsCache>.NativeClassPtr, "getRayIntersectionAllNonAlloc");
			ReflectionMethodsCache.NativeFieldInfoPtr_s_ReflectionMethodsCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionMethodsCache>.NativeClassPtr, "s_ReflectionMethodsCache");
			ReflectionMethodsCache.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionMethodsCache>.NativeClassPtr, 100664564);
			ReflectionMethodsCache.NativeMethodInfoPtr_get_Singleton_Public_Static_get_ReflectionMethodsCache_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionMethodsCache>.NativeClassPtr, 100664565);
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x000025B8 File Offset: 0x000007B8
		public ReflectionMethodsCache(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x0600090B RID: 2315 RVA: 0x0002EDA0 File Offset: 0x0002CFA0
		// (set) Token: 0x0600090C RID: 2316 RVA: 0x0002EDD4 File Offset: 0x0002CFD4
		public unsafe ReflectionMethodsCache.Raycast3DCallback raycast3D
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionMethodsCache.NativeFieldInfoPtr_raycast3D);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReflectionMethodsCache.Raycast3DCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionMethodsCache.NativeFieldInfoPtr_raycast3D), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x0600090D RID: 2317 RVA: 0x0002EDFC File Offset: 0x0002CFFC
		// (set) Token: 0x0600090E RID: 2318 RVA: 0x0002EE30 File Offset: 0x0002D030
		public unsafe ReflectionMethodsCache.RaycastAllCallback raycast3DAll
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionMethodsCache.NativeFieldInfoPtr_raycast3DAll);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReflectionMethodsCache.RaycastAllCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionMethodsCache.NativeFieldInfoPtr_raycast3DAll), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x0600090F RID: 2319 RVA: 0x0002EE58 File Offset: 0x0002D058
		// (set) Token: 0x06000910 RID: 2320 RVA: 0x0002EE8C File Offset: 0x0002D08C
		public unsafe ReflectionMethodsCache.GetRaycastNonAllocCallback getRaycastNonAlloc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionMethodsCache.NativeFieldInfoPtr_getRaycastNonAlloc);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReflectionMethodsCache.GetRaycastNonAllocCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionMethodsCache.NativeFieldInfoPtr_getRaycastNonAlloc), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000911 RID: 2321 RVA: 0x0002EEB4 File Offset: 0x0002D0B4
		// (set) Token: 0x06000912 RID: 2322 RVA: 0x0002EEE8 File Offset: 0x0002D0E8
		public unsafe ReflectionMethodsCache.Raycast2DCallback raycast2D
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionMethodsCache.NativeFieldInfoPtr_raycast2D);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReflectionMethodsCache.Raycast2DCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionMethodsCache.NativeFieldInfoPtr_raycast2D), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000913 RID: 2323 RVA: 0x0002EF10 File Offset: 0x0002D110
		// (set) Token: 0x06000914 RID: 2324 RVA: 0x0002EF44 File Offset: 0x0002D144
		public unsafe ReflectionMethodsCache.GetRayIntersectionAllCallback getRayIntersectionAll
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionMethodsCache.NativeFieldInfoPtr_getRayIntersectionAll);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReflectionMethodsCache.GetRayIntersectionAllCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionMethodsCache.NativeFieldInfoPtr_getRayIntersectionAll), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000915 RID: 2325 RVA: 0x0002EF6C File Offset: 0x0002D16C
		// (set) Token: 0x06000916 RID: 2326 RVA: 0x0002EFA0 File Offset: 0x0002D1A0
		public unsafe ReflectionMethodsCache.GetRayIntersectionAllNonAllocCallback getRayIntersectionAllNonAlloc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionMethodsCache.NativeFieldInfoPtr_getRayIntersectionAllNonAlloc);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReflectionMethodsCache.GetRayIntersectionAllNonAllocCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionMethodsCache.NativeFieldInfoPtr_getRayIntersectionAllNonAlloc), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000917 RID: 2327 RVA: 0x0002EFC8 File Offset: 0x0002D1C8
		// (set) Token: 0x06000918 RID: 2328 RVA: 0x0002EFF3 File Offset: 0x0002D1F3
		public unsafe static ReflectionMethodsCache s_ReflectionMethodsCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ReflectionMethodsCache.NativeFieldInfoPtr_s_ReflectionMethodsCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReflectionMethodsCache>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReflectionMethodsCache.NativeFieldInfoPtr_s_ReflectionMethodsCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000742 RID: 1858
		private static readonly IntPtr NativeFieldInfoPtr_raycast3D;

		// Token: 0x04000743 RID: 1859
		private static readonly IntPtr NativeFieldInfoPtr_raycast3DAll;

		// Token: 0x04000744 RID: 1860
		private static readonly IntPtr NativeFieldInfoPtr_getRaycastNonAlloc;

		// Token: 0x04000745 RID: 1861
		private static readonly IntPtr NativeFieldInfoPtr_raycast2D;

		// Token: 0x04000746 RID: 1862
		private static readonly IntPtr NativeFieldInfoPtr_getRayIntersectionAll;

		// Token: 0x04000747 RID: 1863
		private static readonly IntPtr NativeFieldInfoPtr_getRayIntersectionAllNonAlloc;

		// Token: 0x04000748 RID: 1864
		private static readonly IntPtr NativeFieldInfoPtr_s_ReflectionMethodsCache;

		// Token: 0x04000749 RID: 1865
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400074A RID: 1866
		private static readonly IntPtr NativeMethodInfoPtr_get_Singleton_Public_Static_get_ReflectionMethodsCache_0;

		// Token: 0x0200007D RID: 125
		public sealed class Raycast3DCallback : MulticastDelegate
		{
			// Token: 0x06000919 RID: 2329 RVA: 0x0002F008 File Offset: 0x0002D208
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1003408, XrefRangeEnd = 1003414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Raycast3DCallback(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReflectionMethodsCache.Raycast3DCallback>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionMethodsCache.Raycast3DCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600091A RID: 2330 RVA: 0x0002F080 File Offset: 0x0002D280
			[CallerCount(0)]
			public unsafe bool Invoke(Ray r, out RaycastHit hit, float f, int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref r;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &hit;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref f;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionMethodsCache.Raycast3DCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_Ray_byref_RaycastHit_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600091B RID: 2331 RVA: 0x0002F11C File Offset: 0x0002D31C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1003414, XrefRangeEnd = 1003427, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(Ray r, out RaycastHit hit, float f, int i, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref r;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &hit;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref f;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionMethodsCache.Raycast3DCallback.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Ray_byref_RaycastHit_Single_Int32_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x0600091C RID: 2332 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1003427, XrefRangeEnd = 1003429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool EndInvoke(out RaycastHit hit, IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &hit;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionMethodsCache.Raycast3DCallback.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Boolean_byref_RaycastHit_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600091D RID: 2333 RVA: 0x0002F26C File Offset: 0x0002D46C
			// Note: this type is marked as 'beforefieldinit'.
			static Raycast3DCallback()
			{
				Il2CppClassPointerStore<ReflectionMethodsCache.Raycast3DCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ReflectionMethodsCache>.NativeClassPtr, "Raycast3DCallback");
				ReflectionMethodsCache.Raycast3DCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionMethodsCache.Raycast3DCallback>.NativeClassPtr, 100664566);
				ReflectionMethodsCache.Raycast3DCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_Ray_byref_RaycastHit_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionMethodsCache.Raycast3DCallback>.NativeClassPtr, 100664567);
				ReflectionMethodsCache.Raycast3DCallback.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Ray_byref_RaycastHit_Single_Int32_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionMethodsCache.Raycast3DCallback>.NativeClassPtr, 100664568);
				ReflectionMethodsCache.Raycast3DCallback.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Boolean_byref_RaycastHit_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionMethodsCache.Raycast3DCallback>.NativeClassPtr, 100664569);
			}

			// Token: 0x0600091E RID: 2334 RVA: 0x00015BC9 File Offset: 0x00013DC9
			public Raycast3DCallback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400074B RID: 1867
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400074C RID: 1868
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_Ray_byref_RaycastHit_Single_Int32_0;

			// Token: 0x0400074D RID: 1869
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Ray_byref_RaycastHit_Single_Int32_AsyncCallback_Object_0;

			// Token: 0x0400074E RID: 1870
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Boolean_byref_RaycastHit_IAsyncResult_0;
		}

		// Token: 0x0200007E RID: 126
		public sealed class RaycastAllCallback : MulticastDelegate
		{
			// Token: 0x0600091F RID: 2335 RVA: 0x0002F2E0 File Offset: 0x0002D4E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1003429, XrefRangeEnd = 1003435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RaycastAllCallback(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReflectionMethodsCache.RaycastAllCallback>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionMethodsCache.RaycastAllCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000920 RID: 2336 RVA: 0x0002F358 File Offset: 0x0002D558
			[CallerCount(0)]
			public unsafe Il2CppStructArray<RaycastHit> Invoke(Ray r, float f, int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref r;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref f;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionMethodsCache.RaycastAllCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Il2CppStructArray_1_RaycastHit_Ray_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RaycastHit>>(intPtr3) : null;
			}

			// Token: 0x06000921 RID: 2337 RVA: 0x0002F3E8 File Offset: 0x0002D5E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1003435, XrefRangeEnd = 1003445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(Ray r, float f, int i, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref r;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref f;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionMethodsCache.RaycastAllCallback.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Ray_Single_Int32_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06000922 RID: 2338 RVA: 0x0002F4A8 File Offset: 0x0002D6A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Il2CppStructArray<RaycastHit> EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionMethodsCache.RaycastAllCallback.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Il2CppStructArray_1_RaycastHit_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RaycastHit>>(intPtr3) : null;
				}
			}

			// Token: 0x06000923 RID: 2339 RVA: 0x0002F518 File Offset: 0x0002D718
			// Note: this type is marked as 'beforefieldinit'.
			static RaycastAllCallback()
			{
				Il2CppClassPointerStore<ReflectionMethodsCache.RaycastAllCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ReflectionMethodsCache>.NativeClassPtr, "RaycastAllCallback");
				ReflectionMethodsCache.RaycastAllCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionMethodsCache.RaycastAllCallback>.NativeClassPtr, 100664570);
				ReflectionMethodsCache.RaycastAllCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Il2CppStructArray_1_RaycastHit_Ray_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionMethodsCache.RaycastAllCallback>.NativeClassPtr, 100664571);
				ReflectionMethodsCache.RaycastAllCallback.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Ray_Single_Int32_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionMethodsCache.RaycastAllCallback>.NativeClassPtr, 100664572);
				ReflectionMethodsCache.RaycastAllCallback.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Il2CppStructArray_1_RaycastHit_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionMethodsCache.RaycastAllCallback>.NativeClassPtr, 100664573);
			}

			// Token: 0x06000924 RID: 2340 RVA: 0x00015BC9 File Offset: 0x00013DC9
			public RaycastAllCallback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000925 RID: 2341 RVA: 0x0002F589 File Offset: 0x0002D789
			public static implicit operator ReflectionMethodsCache.RaycastAllCallback(Func<Ray, float, int, Il2CppStructArray<RaycastHit>> A_0)
			{
				return DelegateSupport.ConvertDelegate<ReflectionMethodsCache.RaycastAllCallback>(A_0);
			}

			// Token: 0x06000926 RID: 2342 RVA: 0x0002F591 File Offset: 0x0002D791
			public static ReflectionMethodsCache.RaycastAllCallback operator +(ReflectionMethodsCache.RaycastAllCallback A_0, ReflectionMethodsCache.RaycastAllCallback A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<ReflectionMethodsCache.RaycastAllCallback>();
			}

			// Token: 0x06000927 RID: 2343 RVA: 0x0002F59F File Offset: 0x0002D79F
			public static ReflectionMethodsCache.RaycastAllCallback operator -(ReflectionMethodsCache.RaycastAllCallback A_0, ReflectionMethodsCache.RaycastAllCallback A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<ReflectionMethodsCache.RaycastAllCallback>();
				}
				return delegate2;
			}

			// Token: 0x0400074F RID: 1871
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000750 RID: 1872
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Il2CppStructArray_1_RaycastHit_Ray_Single_Int32_0;

			// Token: 0x04000751 RID: 1873
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Ray_Single_Int32_AsyncCallback_Object_0;

			// Token: 0x04000752 RID: 1874
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Il2CppStructArray_1_RaycastHit_IAsyncResult_0;
		}

		// Token: 0x0200007F RID: 127
		public sealed class GetRaycastNonAllocCallback : MulticastDelegate
		{
			// Token: 0x06000928 RID: 2344 RVA: 0x0002F5B0 File Offset: 0x0002D7B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1003445, XrefRangeEnd = 1003451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GetRaycastNonAllocCallback(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReflectionMethodsCache.GetRaycastNonAllocCallback>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionMethodsCache.GetRaycastNonAllocCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000929 RID: 2345 RVA: 0x0002F628 File Offset: 0x0002D828
			[CallerCount(0)]
			public unsafe int Invoke(Ray r, Il2CppStructArray<RaycastHit> results, float f, int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref r;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(results);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref f;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionMethodsCache.GetRaycastNonAllocCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_Ray_Il2CppStructArray_1_RaycastHit_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600092A RID: 2346 RVA: 0x0002F6C8 File Offset: 0x0002D8C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1003451, XrefRangeEnd = 1003461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(Ray r, Il2CppStructArray<RaycastHit> results, float f, int i, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref r;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(results);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref f;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionMethodsCache.GetRaycastNonAllocCallback.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Ray_Il2CppStructArray_1_RaycastHit_Single_Int32_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x0600092B RID: 2347 RVA: 0x0002F7A0 File Offset: 0x0002D9A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionMethodsCache.GetRaycastNonAllocCallback.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Int32_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600092C RID: 2348 RVA: 0x0002F808 File Offset: 0x0002DA08
			// Note: this type is marked as 'beforefieldinit'.
			static GetRaycastNonAllocCallback()
			{
				Il2CppClassPointerStore<ReflectionMethodsCache.GetRaycastNonAllocCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ReflectionMethodsCache>.NativeClassPtr, "GetRaycastNonAllocCallback");
				ReflectionMethodsCache.GetRaycastNonAllocCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionMethodsCache.GetRaycastNonAllocCallback>.NativeClassPtr, 100664574);
				ReflectionMethodsCache.GetRaycastNonAllocCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_Ray_Il2CppStructArray_1_RaycastHit_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionMethodsCache.GetRaycastNonAllocCallback>.NativeClassPtr, 100664575);
				ReflectionMethodsCache.GetRaycastNonAllocCallback.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Ray_Il2CppStructArray_1_RaycastHit_Single_Int32_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionMethodsCache.GetRaycastNonAllocCallback>.NativeClassPtr, 100664576);
				ReflectionMethodsCache.GetRaycastNonAllocCallback.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Int32_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionMethodsCache.GetRaycastNonAllocCallback>.NativeClassPtr, 100664577);
			}

			// Token: 0x0600092D RID: 2349 RVA: 0x00015BC9 File Offset: 0x00013DC9
			public GetRaycastNonAllocCallback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600092E RID: 2350 RVA: 0x0002F879 File Offset: 0x0002DA79
			public static implicit operator ReflectionMethodsCache.GetRaycastNonAllocCallback(Func<Ray, Il2CppStructArray<RaycastHit>, float, int, int> A_0)
			{
				return DelegateSupport.ConvertDelegate<ReflectionMethodsCache.GetRaycastNonAllocCallback>(A_0);
			}

			// Token: 0x0600092F RID: 2351 RVA: 0x0002F881 File Offset: 0x0002DA81
			public static ReflectionMethodsCache.GetRaycastNonAllocCallback operator +(ReflectionMethodsCache.GetRaycastNonAllocCallback A_0, ReflectionMethodsCache.GetRaycastNonAllocCallback A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<ReflectionMethodsCache.GetRaycastNonAllocCallback>();
			}

			// Token: 0x06000930 RID: 2352 RVA: 0x0002F88F File Offset: 0x0002DA8F
			public static ReflectionMethodsCache.GetRaycastNonAllocCallback operator -(ReflectionMethodsCache.GetRaycastNonAllocCallback A_0, ReflectionMethodsCache.GetRaycastNonAllocCallback A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<ReflectionMethodsCache.GetRaycastNonAllocCallback>();
				}
				return delegate2;
			}

			// Token: 0x04000753 RID: 1875
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000754 RID: 1876
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_Ray_Il2CppStructArray_1_RaycastHit_Single_Int32_0;

			// Token: 0x04000755 RID: 1877
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Ray_Il2CppStructArray_1_RaycastHit_Single_Int32_AsyncCallback_Object_0;

			// Token: 0x04000756 RID: 1878
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Int32_IAsyncResult_0;
		}

		// Token: 0x02000080 RID: 128
		public sealed class Raycast2DCallback : MulticastDelegate
		{
			// Token: 0x06000931 RID: 2353 RVA: 0x0002F8A0 File Offset: 0x0002DAA0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1003461, XrefRangeEnd = 1003467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Raycast2DCallback(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReflectionMethodsCache.Raycast2DCallback>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionMethodsCache.Raycast2DCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000932 RID: 2354 RVA: 0x0002F918 File Offset: 0x0002DB18
			[CallerCount(0)]
			public unsafe RaycastHit2D Invoke(Vector2 p1, Vector2 p2, float f, int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref p1;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref p2;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref f;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionMethodsCache.Raycast2DCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_RaycastHit2D_Vector2_Vector2_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000933 RID: 2355 RVA: 0x0002F9B4 File Offset: 0x0002DBB4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1003467, XrefRangeEnd = 1003479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(Vector2 p1, Vector2 p2, float f, int i, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref p1;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref p2;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref f;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionMethodsCache.Raycast2DCallback.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Vector2_Vector2_Single_Int32_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06000934 RID: 2356 RVA: 0x0002FA88 File Offset: 0x0002DC88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1003479, XrefRangeEnd = 1003481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RaycastHit2D EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionMethodsCache.Raycast2DCallback.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_RaycastHit2D_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000935 RID: 2357 RVA: 0x0002FAF0 File Offset: 0x0002DCF0
			// Note: this type is marked as 'beforefieldinit'.
			static Raycast2DCallback()
			{
				Il2CppClassPointerStore<ReflectionMethodsCache.Raycast2DCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ReflectionMethodsCache>.NativeClassPtr, "Raycast2DCallback");
				ReflectionMethodsCache.Raycast2DCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionMethodsCache.Raycast2DCallback>.NativeClassPtr, 100664578);
				ReflectionMethodsCache.Raycast2DCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_RaycastHit2D_Vector2_Vector2_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionMethodsCache.Raycast2DCallback>.NativeClassPtr, 100664579);
				ReflectionMethodsCache.Raycast2DCallback.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Vector2_Vector2_Single_Int32_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionMethodsCache.Raycast2DCallback>.NativeClassPtr, 100664580);
				ReflectionMethodsCache.Raycast2DCallback.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_RaycastHit2D_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionMethodsCache.Raycast2DCallback>.NativeClassPtr, 100664581);
			}

			// Token: 0x06000936 RID: 2358 RVA: 0x00015BC9 File Offset: 0x00013DC9
			public Raycast2DCallback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000937 RID: 2359 RVA: 0x0002FB61 File Offset: 0x0002DD61
			public static implicit operator ReflectionMethodsCache.Raycast2DCallback(Func<Vector2, Vector2, float, int, RaycastHit2D> A_0)
			{
				return DelegateSupport.ConvertDelegate<ReflectionMethodsCache.Raycast2DCallback>(A_0);
			}

			// Token: 0x06000938 RID: 2360 RVA: 0x0002FB69 File Offset: 0x0002DD69
			public static ReflectionMethodsCache.Raycast2DCallback operator +(ReflectionMethodsCache.Raycast2DCallback A_0, ReflectionMethodsCache.Raycast2DCallback A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<ReflectionMethodsCache.Raycast2DCallback>();
			}

			// Token: 0x06000939 RID: 2361 RVA: 0x0002FB77 File Offset: 0x0002DD77
			public static ReflectionMethodsCache.Raycast2DCallback operator -(ReflectionMethodsCache.Raycast2DCallback A_0, ReflectionMethodsCache.Raycast2DCallback A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<ReflectionMethodsCache.Raycast2DCallback>();
				}
				return delegate2;
			}

			// Token: 0x04000757 RID: 1879
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000758 RID: 1880
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_RaycastHit2D_Vector2_Vector2_Single_Int32_0;

			// Token: 0x04000759 RID: 1881
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Vector2_Vector2_Single_Int32_AsyncCallback_Object_0;

			// Token: 0x0400075A RID: 1882
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_RaycastHit2D_IAsyncResult_0;
		}

		// Token: 0x02000081 RID: 129
		public sealed class GetRayIntersectionAllCallback : MulticastDelegate
		{
			// Token: 0x0600093A RID: 2362 RVA: 0x0002FB88 File Offset: 0x0002DD88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GetRayIntersectionAllCallback(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReflectionMethodsCache.GetRayIntersectionAllCallback>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionMethodsCache.GetRayIntersectionAllCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600093B RID: 2363 RVA: 0x0002FC00 File Offset: 0x0002DE00
			[CallerCount(0)]
			public unsafe Il2CppStructArray<RaycastHit2D> Invoke(Ray r, float f, int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref r;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref f;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionMethodsCache.GetRayIntersectionAllCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Il2CppStructArray_1_RaycastHit2D_Ray_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RaycastHit2D>>(intPtr3) : null;
			}

			// Token: 0x0600093C RID: 2364 RVA: 0x0002FC90 File Offset: 0x0002DE90
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1003481, XrefRangeEnd = 1003491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(Ray r, float f, int i, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref r;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref f;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionMethodsCache.GetRayIntersectionAllCallback.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Ray_Single_Int32_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x0600093D RID: 2365 RVA: 0x0002FD50 File Offset: 0x0002DF50
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Il2CppStructArray<RaycastHit2D> EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionMethodsCache.GetRayIntersectionAllCallback.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Il2CppStructArray_1_RaycastHit2D_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RaycastHit2D>>(intPtr3) : null;
				}
			}

			// Token: 0x0600093E RID: 2366 RVA: 0x0002FDC0 File Offset: 0x0002DFC0
			// Note: this type is marked as 'beforefieldinit'.
			static GetRayIntersectionAllCallback()
			{
				Il2CppClassPointerStore<ReflectionMethodsCache.GetRayIntersectionAllCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ReflectionMethodsCache>.NativeClassPtr, "GetRayIntersectionAllCallback");
				ReflectionMethodsCache.GetRayIntersectionAllCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionMethodsCache.GetRayIntersectionAllCallback>.NativeClassPtr, 100664582);
				ReflectionMethodsCache.GetRayIntersectionAllCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Il2CppStructArray_1_RaycastHit2D_Ray_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionMethodsCache.GetRayIntersectionAllCallback>.NativeClassPtr, 100664583);
				ReflectionMethodsCache.GetRayIntersectionAllCallback.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Ray_Single_Int32_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionMethodsCache.GetRayIntersectionAllCallback>.NativeClassPtr, 100664584);
				ReflectionMethodsCache.GetRayIntersectionAllCallback.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Il2CppStructArray_1_RaycastHit2D_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionMethodsCache.GetRayIntersectionAllCallback>.NativeClassPtr, 100664585);
			}

			// Token: 0x0600093F RID: 2367 RVA: 0x00015BC9 File Offset: 0x00013DC9
			public GetRayIntersectionAllCallback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000940 RID: 2368 RVA: 0x0002FE31 File Offset: 0x0002E031
			public static implicit operator ReflectionMethodsCache.GetRayIntersectionAllCallback(Func<Ray, float, int, Il2CppStructArray<RaycastHit2D>> A_0)
			{
				return DelegateSupport.ConvertDelegate<ReflectionMethodsCache.GetRayIntersectionAllCallback>(A_0);
			}

			// Token: 0x06000941 RID: 2369 RVA: 0x0002FE39 File Offset: 0x0002E039
			public static ReflectionMethodsCache.GetRayIntersectionAllCallback operator +(ReflectionMethodsCache.GetRayIntersectionAllCallback A_0, ReflectionMethodsCache.GetRayIntersectionAllCallback A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<ReflectionMethodsCache.GetRayIntersectionAllCallback>();
			}

			// Token: 0x06000942 RID: 2370 RVA: 0x0002FE47 File Offset: 0x0002E047
			public static ReflectionMethodsCache.GetRayIntersectionAllCallback operator -(ReflectionMethodsCache.GetRayIntersectionAllCallback A_0, ReflectionMethodsCache.GetRayIntersectionAllCallback A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<ReflectionMethodsCache.GetRayIntersectionAllCallback>();
				}
				return delegate2;
			}

			// Token: 0x0400075B RID: 1883
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400075C RID: 1884
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Il2CppStructArray_1_RaycastHit2D_Ray_Single_Int32_0;

			// Token: 0x0400075D RID: 1885
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Ray_Single_Int32_AsyncCallback_Object_0;

			// Token: 0x0400075E RID: 1886
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Il2CppStructArray_1_RaycastHit2D_IAsyncResult_0;
		}

		// Token: 0x02000082 RID: 130
		public sealed class GetRayIntersectionAllNonAllocCallback : MulticastDelegate
		{
			// Token: 0x06000943 RID: 2371 RVA: 0x0002FE58 File Offset: 0x0002E058
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GetRayIntersectionAllNonAllocCallback(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReflectionMethodsCache.GetRayIntersectionAllNonAllocCallback>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionMethodsCache.GetRayIntersectionAllNonAllocCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000944 RID: 2372 RVA: 0x0002FED0 File Offset: 0x0002E0D0
			[CallerCount(0)]
			public unsafe int Invoke(Ray r, Il2CppStructArray<RaycastHit2D> results, float f, int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref r;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(results);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref f;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionMethodsCache.GetRayIntersectionAllNonAllocCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_Ray_Il2CppStructArray_1_RaycastHit2D_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000945 RID: 2373 RVA: 0x0002FF70 File Offset: 0x0002E170
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1003491, XrefRangeEnd = 1003501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(Ray r, Il2CppStructArray<RaycastHit2D> results, float f, int i, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref r;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(results);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref f;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionMethodsCache.GetRayIntersectionAllNonAllocCallback.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Ray_Il2CppStructArray_1_RaycastHit2D_Single_Int32_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06000946 RID: 2374 RVA: 0x00030048 File Offset: 0x0002E248
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionMethodsCache.GetRayIntersectionAllNonAllocCallback.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Int32_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000947 RID: 2375 RVA: 0x000300B0 File Offset: 0x0002E2B0
			// Note: this type is marked as 'beforefieldinit'.
			static GetRayIntersectionAllNonAllocCallback()
			{
				Il2CppClassPointerStore<ReflectionMethodsCache.GetRayIntersectionAllNonAllocCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ReflectionMethodsCache>.NativeClassPtr, "GetRayIntersectionAllNonAllocCallback");
				ReflectionMethodsCache.GetRayIntersectionAllNonAllocCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionMethodsCache.GetRayIntersectionAllNonAllocCallback>.NativeClassPtr, 100664586);
				ReflectionMethodsCache.GetRayIntersectionAllNonAllocCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_Ray_Il2CppStructArray_1_RaycastHit2D_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionMethodsCache.GetRayIntersectionAllNonAllocCallback>.NativeClassPtr, 100664587);
				ReflectionMethodsCache.GetRayIntersectionAllNonAllocCallback.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Ray_Il2CppStructArray_1_RaycastHit2D_Single_Int32_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionMethodsCache.GetRayIntersectionAllNonAllocCallback>.NativeClassPtr, 100664588);
				ReflectionMethodsCache.GetRayIntersectionAllNonAllocCallback.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Int32_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionMethodsCache.GetRayIntersectionAllNonAllocCallback>.NativeClassPtr, 100664589);
			}

			// Token: 0x06000948 RID: 2376 RVA: 0x00015BC9 File Offset: 0x00013DC9
			public GetRayIntersectionAllNonAllocCallback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000949 RID: 2377 RVA: 0x00030121 File Offset: 0x0002E321
			public static implicit operator ReflectionMethodsCache.GetRayIntersectionAllNonAllocCallback(Func<Ray, Il2CppStructArray<RaycastHit2D>, float, int, int> A_0)
			{
				return DelegateSupport.ConvertDelegate<ReflectionMethodsCache.GetRayIntersectionAllNonAllocCallback>(A_0);
			}

			// Token: 0x0600094A RID: 2378 RVA: 0x00030129 File Offset: 0x0002E329
			public static ReflectionMethodsCache.GetRayIntersectionAllNonAllocCallback operator +(ReflectionMethodsCache.GetRayIntersectionAllNonAllocCallback A_0, ReflectionMethodsCache.GetRayIntersectionAllNonAllocCallback A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<ReflectionMethodsCache.GetRayIntersectionAllNonAllocCallback>();
			}

			// Token: 0x0600094B RID: 2379 RVA: 0x00030137 File Offset: 0x0002E337
			public static ReflectionMethodsCache.GetRayIntersectionAllNonAllocCallback operator -(ReflectionMethodsCache.GetRayIntersectionAllNonAllocCallback A_0, ReflectionMethodsCache.GetRayIntersectionAllNonAllocCallback A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<ReflectionMethodsCache.GetRayIntersectionAllNonAllocCallback>();
				}
				return delegate2;
			}

			// Token: 0x0400075F RID: 1887
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000760 RID: 1888
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_Ray_Il2CppStructArray_1_RaycastHit2D_Single_Int32_0;

			// Token: 0x04000761 RID: 1889
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Ray_Il2CppStructArray_1_RaycastHit2D_Single_Int32_AsyncCallback_Object_0;

			// Token: 0x04000762 RID: 1890
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Int32_IAsyncResult_0;
		}
	}
}
