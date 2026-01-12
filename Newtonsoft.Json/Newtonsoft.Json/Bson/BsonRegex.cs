using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x02000150 RID: 336
	public class BsonRegex : BsonToken
	{
		// Token: 0x1700048D RID: 1165
		// (set) Token: 0x06001110 RID: 4368 RVA: 0x00061144 File Offset: 0x0005F344
		public unsafe BsonString Pattern
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BsonRegex.NativeMethodInfoPtr_set_Pattern_Public_set_Void_BsonString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700048E RID: 1166
		// (set) Token: 0x06001111 RID: 4369 RVA: 0x000611A0 File Offset: 0x0005F3A0
		public unsafe BsonString Options
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BsonRegex.NativeMethodInfoPtr_set_Options_Public_set_Void_BsonString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001112 RID: 4370 RVA: 0x000611FC File Offset: 0x0005F3FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 901448, XrefRangeEnd = 901461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BsonRegex(string pattern, string options)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BsonRegex>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pattern);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BsonRegex.NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06001113 RID: 4371 RVA: 0x00061278 File Offset: 0x0005F478
		public unsafe override BsonType Type
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BsonRegex.NativeMethodInfoPtr_get_Type_Public_Virtual_get_BsonType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001114 RID: 4372 RVA: 0x000612D4 File Offset: 0x0005F4D4
		// Note: this type is marked as 'beforefieldinit'.
		static BsonRegex()
		{
			Il2CppClassPointerStore<BsonRegex>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Bson", "BsonRegex");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BsonRegex>.NativeClassPtr);
			BsonRegex.NativeFieldInfoPtr_field_Private_BsonString_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BsonRegex>.NativeClassPtr, "<Pattern>k__BackingField");
			BsonRegex.NativeFieldInfoPtr_field_Private_BsonString_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BsonRegex>.NativeClassPtr, "<Options>k__BackingField");
			BsonRegex.NativeMethodInfoPtr_set_Pattern_Public_set_Void_BsonString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BsonRegex>.NativeClassPtr, 100665673);
			BsonRegex.NativeMethodInfoPtr_set_Options_Public_set_Void_BsonString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BsonRegex>.NativeClassPtr, 100665674);
			BsonRegex.NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BsonRegex>.NativeClassPtr, 100665675);
			BsonRegex.NativeMethodInfoPtr_get_Type_Public_Virtual_get_BsonType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BsonRegex>.NativeClassPtr, 100665676);
		}

		// Token: 0x06001115 RID: 4373 RVA: 0x00060C38 File Offset: 0x0005EE38
		public BsonRegex(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x06001116 RID: 4374 RVA: 0x0006137C File Offset: 0x0005F57C
		// (set) Token: 0x06001117 RID: 4375 RVA: 0x000613B0 File Offset: 0x0005F5B0
		public unsafe BsonString field_Private_BsonString_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BsonRegex.NativeFieldInfoPtr_field_Private_BsonString_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BsonString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BsonRegex.NativeFieldInfoPtr_field_Private_BsonString_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x06001118 RID: 4376 RVA: 0x000613D8 File Offset: 0x0005F5D8
		// (set) Token: 0x06001119 RID: 4377 RVA: 0x0006140C File Offset: 0x0005F60C
		public unsafe BsonString field_Private_BsonString_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BsonRegex.NativeFieldInfoPtr_field_Private_BsonString_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BsonString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BsonRegex.NativeFieldInfoPtr_field_Private_BsonString_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000D0F RID: 3343
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_BsonString_0;

		// Token: 0x04000D10 RID: 3344
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_BsonString_1;

		// Token: 0x04000D11 RID: 3345
		private static readonly IntPtr NativeMethodInfoPtr_set_Pattern_Public_set_Void_BsonString_0;

		// Token: 0x04000D12 RID: 3346
		private static readonly IntPtr NativeMethodInfoPtr_set_Options_Public_set_Void_BsonString_0;

		// Token: 0x04000D13 RID: 3347
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;

		// Token: 0x04000D14 RID: 3348
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_Virtual_get_BsonType_0;
	}
}
