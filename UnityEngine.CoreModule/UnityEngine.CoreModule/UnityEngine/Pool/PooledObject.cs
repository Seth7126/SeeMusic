using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Pool
{
	// Token: 0x020007F0 RID: 2032
	public sealed class PooledObject<T> : ValueType where T : class
	{
		// Token: 0x0600296F RID: 10607 RVA: 0x000832C0 File Offset: 0x000814C0
		[CallerCount(141)]
		[CachedScanResults(RefRangeStart = 4319, RefRangeEnd = 4460, XrefRangeStart = 4319, XrefRangeEnd = 4460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PooledObject(T value, IObjectPool<T> pool)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PooledObject<T>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = value;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pool);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PooledObject<T>.NativeMethodInfoPtr__ctor_Internal_Void_T_IObjectPool_1_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x06002970 RID: 10608 RVA: 0x00083380 File Offset: 0x00081580
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 840415, RefRangeEnd = 840423, XrefRangeStart = 840410, XrefRangeEnd = 840415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PooledObject<T>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002971 RID: 10609 RVA: 0x000833C8 File Offset: 0x000815C8
		// Note: this type is marked as 'beforefieldinit'.
		static PooledObject()
		{
			Il2CppClassPointerStore<PooledObject<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Pool", "PooledObject`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PooledObject<T>>.NativeClassPtr);
			PooledObject<T>.NativeFieldInfoPtr_m_ToReturn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PooledObject<T>>.NativeClassPtr, "m_ToReturn");
			PooledObject<T>.NativeFieldInfoPtr_m_Pool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PooledObject<T>>.NativeClassPtr, "m_Pool");
			PooledObject<T>.NativeMethodInfoPtr__ctor_Internal_Void_T_IObjectPool_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PooledObject<T>>.NativeClassPtr, 100666290);
			PooledObject<T>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PooledObject<T>>.NativeClassPtr, 100666291);
		}

		// Token: 0x06002972 RID: 10610 RVA: 0x00004B12 File Offset: 0x00002D12
		public PooledObject(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002973 RID: 10611 RVA: 0x00083483 File Offset: 0x00081683
		public PooledObject()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PooledObject<T>>.NativeClassPtr))
		{
		}

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x06002974 RID: 10612 RVA: 0x00083498 File Offset: 0x00081698
		// (set) Token: 0x06002975 RID: 10613 RVA: 0x000834C4 File Offset: 0x000816C4
		public unsafe T m_ToReturn
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PooledObject<T>.NativeFieldInfoPtr_m_ToReturn);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PooledObject<T>.NativeFieldInfoPtr_m_ToReturn);
				Type typeFromHandle = typeof(T);
				if (!typeFromHandle.IsValueType)
				{
					if (!string.Equals(typeFromHandle.FullName, "System.String"))
					{
						IntPtr intPtr4;
						IntPtr intPtr3 = (intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase));
						if (intPtr3 != 0)
						{
							intPtr4 = intPtr3;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
							{
								IntPtr intPtr5 = intPtr3;
								cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
								return;
							}
						}
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
					}
					else
					{
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
					}
				}
				else
				{
					*intPtr2 = value;
				}
			}
		}

		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x06002976 RID: 10614 RVA: 0x00083580 File Offset: 0x00081780
		// (set) Token: 0x06002977 RID: 10615 RVA: 0x000835B4 File Offset: 0x000817B4
		public unsafe IObjectPool<T> m_Pool
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PooledObject<T>.NativeFieldInfoPtr_m_Pool);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IObjectPool<T>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PooledObject<T>.NativeFieldInfoPtr_m_Pool), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001848 RID: 6216
		private static readonly IntPtr NativeFieldInfoPtr_m_ToReturn;

		// Token: 0x04001849 RID: 6217
		private static readonly IntPtr NativeFieldInfoPtr_m_Pool;

		// Token: 0x0400184A RID: 6218
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_T_IObjectPool_1_T_0;

		// Token: 0x0400184B RID: 6219
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;
	}
}
