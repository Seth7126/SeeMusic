using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x020000EE RID: 238
	public sealed class DTSubString : ValueType
	{
		// Token: 0x17000233 RID: 563
		public unsafe char this[int relativeIndex]
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1229885, RefRangeEnd = 1229887, XrefRangeStart = 1229885, XrefRangeEnd = 1229885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref relativeIndex;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DTSubString.NativeMethodInfoPtr_get_Item_Internal_get_Char_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}
		}

		// Token: 0x06000CB6 RID: 3254 RVA: 0x0004CDF8 File Offset: 0x0004AFF8
		// Note: this type is marked as 'beforefieldinit'.
		static DTSubString()
		{
			Il2CppClassPointerStore<DTSubString>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "DTSubString");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DTSubString>.NativeClassPtr);
			DTSubString.NativeFieldInfoPtr_s = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DTSubString>.NativeClassPtr, "s");
			DTSubString.NativeFieldInfoPtr_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DTSubString>.NativeClassPtr, "index");
			DTSubString.NativeFieldInfoPtr_length = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DTSubString>.NativeClassPtr, "length");
			DTSubString.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DTSubString>.NativeClassPtr, "type");
			DTSubString.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DTSubString>.NativeClassPtr, "value");
			DTSubString.NativeMethodInfoPtr_get_Item_Internal_get_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DTSubString>.NativeClassPtr, 100665239);
		}

		// Token: 0x06000CB7 RID: 3255 RVA: 0x00007B0B File Offset: 0x00005D0B
		public DTSubString(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000CB8 RID: 3256 RVA: 0x0004CEA0 File Offset: 0x0004B0A0
		public DTSubString()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DTSubString>.NativeClassPtr))
		{
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000CB9 RID: 3257 RVA: 0x0004CEB4 File Offset: 0x0004B0B4
		// (set) Token: 0x06000CBA RID: 3258 RVA: 0x0004CEE6 File Offset: 0x0004B0E6
		public ReadOnlySpan<char> s
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DTSubString.NativeFieldInfoPtr_s);
				return new ReadOnlySpan<char>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ReadOnlySpan<char>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DTSubString.NativeFieldInfoPtr_s), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ReadOnlySpan<char>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000CBB RID: 3259 RVA: 0x0004CF1C File Offset: 0x0004B11C
		// (set) Token: 0x06000CBC RID: 3260 RVA: 0x0004CF44 File Offset: 0x0004B144
		public unsafe int index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DTSubString.NativeFieldInfoPtr_index);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DTSubString.NativeFieldInfoPtr_index)) = value;
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000CBD RID: 3261 RVA: 0x0004CF68 File Offset: 0x0004B168
		// (set) Token: 0x06000CBE RID: 3262 RVA: 0x0004CF90 File Offset: 0x0004B190
		public unsafe int length
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DTSubString.NativeFieldInfoPtr_length);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DTSubString.NativeFieldInfoPtr_length)) = value;
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000CBF RID: 3263 RVA: 0x0004CFB4 File Offset: 0x0004B1B4
		// (set) Token: 0x06000CC0 RID: 3264 RVA: 0x0004CFDC File Offset: 0x0004B1DC
		public unsafe DTSubStringType type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DTSubString.NativeFieldInfoPtr_type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DTSubString.NativeFieldInfoPtr_type)) = value;
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000CC1 RID: 3265 RVA: 0x0004D000 File Offset: 0x0004B200
		// (set) Token: 0x06000CC2 RID: 3266 RVA: 0x0004D028 File Offset: 0x0004B228
		public unsafe int value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DTSubString.NativeFieldInfoPtr_value);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DTSubString.NativeFieldInfoPtr_value)) = value;
			}
		}

		// Token: 0x04000B9E RID: 2974
		private static readonly IntPtr NativeFieldInfoPtr_s;

		// Token: 0x04000B9F RID: 2975
		private static readonly IntPtr NativeFieldInfoPtr_index;

		// Token: 0x04000BA0 RID: 2976
		private static readonly IntPtr NativeFieldInfoPtr_length;

		// Token: 0x04000BA1 RID: 2977
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x04000BA2 RID: 2978
		private static readonly IntPtr NativeFieldInfoPtr_value;

		// Token: 0x04000BA3 RID: 2979
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Internal_get_Char_Int32_0;
	}
}
