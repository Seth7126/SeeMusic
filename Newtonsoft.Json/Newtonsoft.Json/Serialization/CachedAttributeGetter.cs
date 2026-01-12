using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000B9 RID: 185
	public static class CachedAttributeGetter<T> : Object where T : Attribute
	{
		// Token: 0x06000829 RID: 2089 RVA: 0x0002DA78 File Offset: 0x0002BC78
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 887704, RefRangeEnd = 887708, XrefRangeStart = 887679, XrefRangeEnd = 887704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T GetAttribute(Object type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CachedAttributeGetter<T>.NativeMethodInfoPtr_GetAttribute_Public_Static_T_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x0002DAD0 File Offset: 0x0002BCD0
		// Note: this type is marked as 'beforefieldinit'.
		static CachedAttributeGetter()
		{
			Il2CppClassPointerStore<CachedAttributeGetter<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Serialization", "CachedAttributeGetter`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CachedAttributeGetter<T>>.NativeClassPtr);
			CachedAttributeGetter<T>.NativeFieldInfoPtr_TypeAttributeCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CachedAttributeGetter<T>>.NativeClassPtr, "TypeAttributeCache");
			CachedAttributeGetter<T>.NativeMethodInfoPtr_GetAttribute_Public_Static_T_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CachedAttributeGetter<T>>.NativeClassPtr, 100664334);
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x00002B3B File Offset: 0x00000D3B
		public CachedAttributeGetter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x0600082C RID: 2092 RVA: 0x0002DB64 File Offset: 0x0002BD64
		// (set) Token: 0x0600082D RID: 2093 RVA: 0x0002DB8F File Offset: 0x0002BD8F
		public unsafe static ThreadSafeStore<Object, T> TypeAttributeCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CachedAttributeGetter<T>.NativeFieldInfoPtr_TypeAttributeCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThreadSafeStore<Object, T>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CachedAttributeGetter<T>.NativeFieldInfoPtr_TypeAttributeCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000668 RID: 1640
		private static readonly IntPtr NativeFieldInfoPtr_TypeAttributeCache;

		// Token: 0x04000669 RID: 1641
		private static readonly IntPtr NativeMethodInfoPtr_GetAttribute_Public_Static_T_Object_0;
	}
}
