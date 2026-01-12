using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Runtime.Remoting.Services
{
	// Token: 0x02000440 RID: 1088
	public class TrackingServices : Object
	{
		// Token: 0x06003533 RID: 13619 RVA: 0x00129C88 File Offset: 0x00127E88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1321391, XrefRangeEnd = 1321422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void NotifyMarshaledObject(Object obj, ObjRef or)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(or);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackingServices.NativeMethodInfoPtr_NotifyMarshaledObject_Internal_Static_Void_Object_ObjRef_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003534 RID: 13620 RVA: 0x00129CEC File Offset: 0x00127EEC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1321453, RefRangeEnd = 1321454, XrefRangeStart = 1321422, XrefRangeEnd = 1321453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void NotifyUnmarshaledObject(Object obj, ObjRef or)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(or);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackingServices.NativeMethodInfoPtr_NotifyUnmarshaledObject_Internal_Static_Void_Object_ObjRef_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003535 RID: 13621 RVA: 0x00129D50 File Offset: 0x00127F50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1321485, RefRangeEnd = 1321486, XrefRangeStart = 1321454, XrefRangeEnd = 1321485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void NotifyDisconnectedObject(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackingServices.NativeMethodInfoPtr_NotifyDisconnectedObject_Internal_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003536 RID: 13622 RVA: 0x00129D9C File Offset: 0x00127F9C
		// Note: this type is marked as 'beforefieldinit'.
		static TrackingServices()
		{
			Il2CppClassPointerStore<TrackingServices>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Services", "TrackingServices");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TrackingServices>.NativeClassPtr);
			TrackingServices.NativeFieldInfoPtr__handlers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackingServices>.NativeClassPtr, "_handlers");
			TrackingServices.NativeMethodInfoPtr_NotifyMarshaledObject_Internal_Static_Void_Object_ObjRef_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackingServices>.NativeClassPtr, 100670775);
			TrackingServices.NativeMethodInfoPtr_NotifyUnmarshaledObject_Internal_Static_Void_Object_ObjRef_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackingServices>.NativeClassPtr, 100670776);
			TrackingServices.NativeMethodInfoPtr_NotifyDisconnectedObject_Internal_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackingServices>.NativeClassPtr, 100670777);
		}

		// Token: 0x06003537 RID: 13623 RVA: 0x0000215C File Offset: 0x0000035C
		public TrackingServices(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000BB8 RID: 3000
		// (get) Token: 0x06003538 RID: 13624 RVA: 0x00129E1C File Offset: 0x0012801C
		// (set) Token: 0x06003539 RID: 13625 RVA: 0x00129E47 File Offset: 0x00128047
		public unsafe static ArrayList _handlers
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TrackingServices.NativeFieldInfoPtr__handlers, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TrackingServices.NativeFieldInfoPtr__handlers, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002E63 RID: 11875
		private static readonly IntPtr NativeFieldInfoPtr__handlers;

		// Token: 0x04002E64 RID: 11876
		private static readonly IntPtr NativeMethodInfoPtr_NotifyMarshaledObject_Internal_Static_Void_Object_ObjRef_0;

		// Token: 0x04002E65 RID: 11877
		private static readonly IntPtr NativeMethodInfoPtr_NotifyUnmarshaledObject_Internal_Static_Void_Object_ObjRef_0;

		// Token: 0x04002E66 RID: 11878
		private static readonly IntPtr NativeMethodInfoPtr_NotifyDisconnectedObject_Internal_Static_Void_Object_0;
	}
}
