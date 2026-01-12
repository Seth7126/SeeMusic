using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace ForieroEngine.EnumUtilities
{
	// Token: 0x020000A0 RID: 160
	public sealed class ValueAttribute<T, Y> : ValueType where T : new() where Y : Attribute
	{
		// Token: 0x06000464 RID: 1124 RVA: 0x000151C8 File Offset: 0x000133C8
		[CallerCount(0)]
		public unsafe ValueAttribute(T value, Y attribute)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValueAttribute<T, Y>>.NativeClassPtr))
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
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(Y).IsValueType)
			{
				Y y = attribute;
				intPtr2 = ((y is string) ? IL2CPP.ManagedStringToIl2Cpp(y as string) : IL2CPP.Il2CppObjectBaseToPtr(y as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref attribute;
			}
			ptr3 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(ValueAttribute<T, Y>.NativeMethodInfoPtr__ctor_Internal_Void_T_Y_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x000152C4 File Offset: 0x000134C4
		// Note: this type is marked as 'beforefieldinit'.
		static ValueAttribute()
		{
			Il2CppClassPointerStore<ValueAttribute<T, Y>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("ForieroEngine.dll", "ForieroEngine.EnumUtilities", "ValueAttribute`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<Y>.NativeClassPtr))
			})).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ValueAttribute<T, Y>>.NativeClassPtr);
			ValueAttribute<T, Y>.NativeFieldInfoPtr_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueAttribute<T, Y>>.NativeClassPtr, "Value");
			ValueAttribute<T, Y>.NativeFieldInfoPtr_Attribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueAttribute<T, Y>>.NativeClassPtr, "Attribute");
			ValueAttribute<T, Y>.NativeMethodInfoPtr__ctor_Internal_Void_T_Y_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueAttribute<T, Y>>.NativeClassPtr, 100663709);
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x0000C60C File Offset: 0x0000A80C
		public ValueAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x0001537D File Offset: 0x0001357D
		public ValueAttribute()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValueAttribute<T, Y>>.NativeClassPtr))
		{
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000468 RID: 1128 RVA: 0x00015390 File Offset: 0x00013590
		// (set) Token: 0x06000469 RID: 1129 RVA: 0x000153BC File Offset: 0x000135BC
		public unsafe T Value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueAttribute<T, Y>.NativeFieldInfoPtr_Value);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueAttribute<T, Y>.NativeFieldInfoPtr_Value);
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

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x0600046A RID: 1130 RVA: 0x00015478 File Offset: 0x00013678
		// (set) Token: 0x0600046B RID: 1131 RVA: 0x000154A4 File Offset: 0x000136A4
		public unsafe Y Attribute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueAttribute<T, Y>.NativeFieldInfoPtr_Attribute);
				return IL2CPP.PointerToValueGeneric<Y>(intPtr, true, false);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueAttribute<T, Y>.NativeFieldInfoPtr_Attribute);
				Type typeFromHandle = typeof(Y);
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

		// Token: 0x040002FC RID: 764
		private static readonly IntPtr NativeFieldInfoPtr_Value;

		// Token: 0x040002FD RID: 765
		private static readonly IntPtr NativeFieldInfoPtr_Attribute;

		// Token: 0x040002FE RID: 766
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_T_Y_0;
	}
}
