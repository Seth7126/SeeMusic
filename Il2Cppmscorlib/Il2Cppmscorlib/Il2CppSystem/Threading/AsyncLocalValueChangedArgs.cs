using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Il2CppSystem.Threading
{
	// Token: 0x02000245 RID: 581
	public sealed class AsyncLocalValueChangedArgs<T> : ValueType
	{
		// Token: 0x06001CE3 RID: 7395 RVA: 0x000AD5BC File Offset: 0x000AB7BC
		// Note: this type is marked as 'beforefieldinit'.
		static AsyncLocalValueChangedArgs()
		{
			Il2CppClassPointerStore<AsyncLocalValueChangedArgs<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "AsyncLocalValueChangedArgs`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AsyncLocalValueChangedArgs<T>>.NativeClassPtr);
			AsyncLocalValueChangedArgs<T>.NativeFieldInfoPtr_field_Private_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncLocalValueChangedArgs<T>>.NativeClassPtr, "<PreviousValue>k__BackingField");
			AsyncLocalValueChangedArgs<T>.NativeFieldInfoPtr_field_Private_T_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncLocalValueChangedArgs<T>>.NativeClassPtr, "<CurrentValue>k__BackingField");
			AsyncLocalValueChangedArgs<T>.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncLocalValueChangedArgs<T>>.NativeClassPtr, "<ThreadContextChanged>k__BackingField");
		}

		// Token: 0x06001CE4 RID: 7396 RVA: 0x00007B0B File Offset: 0x00005D0B
		public AsyncLocalValueChangedArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001CE5 RID: 7397 RVA: 0x000AD663 File Offset: 0x000AB863
		public AsyncLocalValueChangedArgs()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AsyncLocalValueChangedArgs<T>>.NativeClassPtr))
		{
		}

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x06001CE6 RID: 7398 RVA: 0x000AD678 File Offset: 0x000AB878
		// (set) Token: 0x06001CE7 RID: 7399 RVA: 0x000AD6A4 File Offset: 0x000AB8A4
		public unsafe T field_Private_T_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncLocalValueChangedArgs<T>.NativeFieldInfoPtr_field_Private_T_0);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncLocalValueChangedArgs<T>.NativeFieldInfoPtr_field_Private_T_0);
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

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x06001CE8 RID: 7400 RVA: 0x000AD760 File Offset: 0x000AB960
		// (set) Token: 0x06001CE9 RID: 7401 RVA: 0x000AD78C File Offset: 0x000AB98C
		public unsafe T field_Private_T_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncLocalValueChangedArgs<T>.NativeFieldInfoPtr_field_Private_T_1);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncLocalValueChangedArgs<T>.NativeFieldInfoPtr_field_Private_T_1);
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

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x06001CEA RID: 7402 RVA: 0x000AD848 File Offset: 0x000ABA48
		// (set) Token: 0x06001CEB RID: 7403 RVA: 0x000AD870 File Offset: 0x000ABA70
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncLocalValueChangedArgs<T>.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncLocalValueChangedArgs<T>.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x04001C7C RID: 7292
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_T_0;

		// Token: 0x04001C7D RID: 7293
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_T_1;

		// Token: 0x04001C7E RID: 7294
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;
	}
}
