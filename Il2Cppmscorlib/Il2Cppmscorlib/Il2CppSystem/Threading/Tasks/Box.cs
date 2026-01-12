using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x020002C9 RID: 713
	public class Box<T> : Object
	{
		// Token: 0x060022DD RID: 8925 RVA: 0x000C9274 File Offset: 0x000C7474
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1297305, RefRangeEnd = 1297306, XrefRangeStart = 1297304, XrefRangeEnd = 1297305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Box(T value)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Box<T>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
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
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Box<T>.NativeMethodInfoPtr__ctor_Internal_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x060022DE RID: 8926 RVA: 0x000C9314 File Offset: 0x000C7514
		// Note: this type is marked as 'beforefieldinit'.
		static Box()
		{
			Il2CppClassPointerStore<Box<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "Box`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Box<T>>.NativeClassPtr);
			Box<T>.NativeFieldInfoPtr_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Box<T>>.NativeClassPtr, "Value");
			Box<T>.NativeMethodInfoPtr__ctor_Internal_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Box<T>>.NativeClassPtr, 100668443);
		}

		// Token: 0x060022DF RID: 8927 RVA: 0x0000215C File Offset: 0x0000035C
		public Box(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x060022E0 RID: 8928 RVA: 0x000C93A8 File Offset: 0x000C75A8
		// (set) Token: 0x060022E1 RID: 8929 RVA: 0x000C93D4 File Offset: 0x000C75D4
		public unsafe T Value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Box<T>.NativeFieldInfoPtr_Value);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Box<T>.NativeFieldInfoPtr_Value);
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

		// Token: 0x04002074 RID: 8308
		private static readonly IntPtr NativeFieldInfoPtr_Value;

		// Token: 0x04002075 RID: 8309
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_T_0;
	}
}
