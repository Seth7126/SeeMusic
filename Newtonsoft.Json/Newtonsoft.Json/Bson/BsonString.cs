using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x0200014F RID: 335
	public class BsonString : BsonValue
	{
		// Token: 0x0600110B RID: 4363 RVA: 0x0006101C File Offset: 0x0005F21C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 901446, XrefRangeEnd = 901448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BsonString(Object value, bool includeLength)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BsonString>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref includeLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BsonString.NativeMethodInfoPtr__ctor_Public_Void_Object_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600110C RID: 4364 RVA: 0x00061094 File Offset: 0x0005F294
		// Note: this type is marked as 'beforefieldinit'.
		static BsonString()
		{
			Il2CppClassPointerStore<BsonString>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Bson", "BsonString");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BsonString>.NativeClassPtr);
			BsonString.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BsonString>.NativeClassPtr, "<IncludeLength>k__BackingField");
			BsonString.NativeMethodInfoPtr__ctor_Public_Void_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BsonString>.NativeClassPtr, 100665672);
		}

		// Token: 0x0600110D RID: 4365 RVA: 0x000610EC File Offset: 0x0005F2EC
		public BsonString(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x0600110E RID: 4366 RVA: 0x000610F8 File Offset: 0x0005F2F8
		// (set) Token: 0x0600110F RID: 4367 RVA: 0x00061120 File Offset: 0x0005F320
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BsonString.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BsonString.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x04000D0D RID: 3341
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000D0E RID: 3342
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_Boolean_0;
	}
}
