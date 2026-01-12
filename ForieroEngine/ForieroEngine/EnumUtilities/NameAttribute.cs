using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace ForieroEngine.EnumUtilities
{
	// Token: 0x0200009E RID: 158
	public sealed class NameAttribute<Y> : ValueType where Y : Attribute
	{
		// Token: 0x06000456 RID: 1110 RVA: 0x00014E10 File Offset: 0x00013010
		[CallerCount(141)]
		[CachedScanResults(RefRangeStart = 4319, RefRangeEnd = 4460, XrefRangeStart = 4319, XrefRangeEnd = 4460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NameAttribute(string name, Y attribute)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NameAttribute<Y>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(Y).IsValueType)
			{
				Y y = attribute;
				intPtr = ((y is string) ? IL2CPP.ManagedStringToIl2Cpp(y as string) : IL2CPP.Il2CppObjectBaseToPtr(y as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref attribute;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(NameAttribute<Y>.NativeMethodInfoPtr__ctor_Internal_Void_String_Y_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x00014ED0 File Offset: 0x000130D0
		// Note: this type is marked as 'beforefieldinit'.
		static NameAttribute()
		{
			Il2CppClassPointerStore<NameAttribute<Y>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("ForieroEngine.dll", "ForieroEngine.EnumUtilities", "NameAttribute`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<Y>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NameAttribute<Y>>.NativeClassPtr);
			NameAttribute<Y>.NativeFieldInfoPtr_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameAttribute<Y>>.NativeClassPtr, "Name");
			NameAttribute<Y>.NativeFieldInfoPtr_Attribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameAttribute<Y>>.NativeClassPtr, "Attribute");
			NameAttribute<Y>.NativeMethodInfoPtr__ctor_Internal_Void_String_Y_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameAttribute<Y>>.NativeClassPtr, 100663707);
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x0000C60C File Offset: 0x0000A80C
		public NameAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x00014F77 File Offset: 0x00013177
		public NameAttribute()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NameAttribute<Y>>.NativeClassPtr))
		{
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x0600045A RID: 1114 RVA: 0x00014F8C File Offset: 0x0001318C
		// (set) Token: 0x0600045B RID: 1115 RVA: 0x00014FB5 File Offset: 0x000131B5
		public unsafe string Name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameAttribute<Y>.NativeFieldInfoPtr_Name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameAttribute<Y>.NativeFieldInfoPtr_Name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x0600045C RID: 1116 RVA: 0x00014FDC File Offset: 0x000131DC
		// (set) Token: 0x0600045D RID: 1117 RVA: 0x00015008 File Offset: 0x00013208
		public unsafe Y Attribute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameAttribute<Y>.NativeFieldInfoPtr_Attribute);
				return IL2CPP.PointerToValueGeneric<Y>(intPtr, true, false);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameAttribute<Y>.NativeFieldInfoPtr_Attribute);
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

		// Token: 0x040002F7 RID: 759
		private static readonly IntPtr NativeFieldInfoPtr_Name;

		// Token: 0x040002F8 RID: 760
		private static readonly IntPtr NativeFieldInfoPtr_Attribute;

		// Token: 0x040002F9 RID: 761
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_Y_0;
	}
}
