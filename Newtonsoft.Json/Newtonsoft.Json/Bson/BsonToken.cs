using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x0200014B RID: 331
	public class BsonToken : Object
	{
		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x060010F0 RID: 4336 RVA: 0x0006091C File Offset: 0x0005EB1C
		public unsafe virtual BsonType Type
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BsonToken.NativeMethodInfoPtr_get_Type_Public_Abstract_Virtual_New_get_BsonType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000482 RID: 1154
		// (set) Token: 0x060010F1 RID: 4337 RVA: 0x00060978 File Offset: 0x0005EB78
		public unsafe BsonToken Parent
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BsonToken.NativeMethodInfoPtr_set_Parent_Public_set_Void_BsonToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060010F2 RID: 4338 RVA: 0x000609D4 File Offset: 0x0005EBD4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BsonToken()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BsonToken>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BsonToken.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010F3 RID: 4339 RVA: 0x00060A20 File Offset: 0x0005EC20
		// Note: this type is marked as 'beforefieldinit'.
		static BsonToken()
		{
			Il2CppClassPointerStore<BsonToken>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Bson", "BsonToken");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BsonToken>.NativeClassPtr);
			BsonToken.NativeFieldInfoPtr_field_Private_BsonToken_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BsonToken>.NativeClassPtr, "<Parent>k__BackingField");
			BsonToken.NativeMethodInfoPtr_get_Type_Public_Abstract_Virtual_New_get_BsonType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BsonToken>.NativeClassPtr, 100665663);
			BsonToken.NativeMethodInfoPtr_set_Parent_Public_set_Void_BsonToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BsonToken>.NativeClassPtr, 100665664);
			BsonToken.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BsonToken>.NativeClassPtr, 100665665);
		}

		// Token: 0x060010F4 RID: 4340 RVA: 0x00002B3B File Offset: 0x00000D3B
		public BsonToken(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x060010F5 RID: 4341 RVA: 0x00060AA0 File Offset: 0x0005ECA0
		// (set) Token: 0x060010F6 RID: 4342 RVA: 0x00060AD4 File Offset: 0x0005ECD4
		public unsafe BsonToken field_Private_BsonToken_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BsonToken.NativeFieldInfoPtr_field_Private_BsonToken_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BsonToken>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BsonToken.NativeFieldInfoPtr_field_Private_BsonToken_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000CFF RID: 3327
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_BsonToken_0;

		// Token: 0x04000D00 RID: 3328
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_Abstract_Virtual_New_get_BsonType_0;

		// Token: 0x04000D01 RID: 3329
		private static readonly IntPtr NativeMethodInfoPtr_set_Parent_Public_set_Void_BsonToken_0;

		// Token: 0x04000D02 RID: 3330
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
