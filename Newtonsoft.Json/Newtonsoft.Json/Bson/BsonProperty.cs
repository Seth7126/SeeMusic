using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x02000151 RID: 337
	public class BsonProperty : Object
	{
		// Token: 0x17000492 RID: 1170
		// (set) Token: 0x0600111A RID: 4378 RVA: 0x00061434 File Offset: 0x0005F634
		public unsafe BsonString Name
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BsonProperty.NativeMethodInfoPtr_set_Name_Public_set_Void_BsonString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000493 RID: 1171
		// (set) Token: 0x0600111B RID: 4379 RVA: 0x00061490 File Offset: 0x0005F690
		public unsafe BsonToken Value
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BsonProperty.NativeMethodInfoPtr_set_Value_Public_set_Void_BsonToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600111C RID: 4380 RVA: 0x000614EC File Offset: 0x0005F6EC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BsonProperty()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BsonProperty>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BsonProperty.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600111D RID: 4381 RVA: 0x00061538 File Offset: 0x0005F738
		// Note: this type is marked as 'beforefieldinit'.
		static BsonProperty()
		{
			Il2CppClassPointerStore<BsonProperty>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Bson", "BsonProperty");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BsonProperty>.NativeClassPtr);
			BsonProperty.NativeFieldInfoPtr_field_Private_BsonString_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BsonProperty>.NativeClassPtr, "<Name>k__BackingField");
			BsonProperty.NativeFieldInfoPtr_field_Private_BsonToken_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BsonProperty>.NativeClassPtr, "<Value>k__BackingField");
			BsonProperty.NativeMethodInfoPtr_set_Name_Public_set_Void_BsonString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BsonProperty>.NativeClassPtr, 100665677);
			BsonProperty.NativeMethodInfoPtr_set_Value_Public_set_Void_BsonToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BsonProperty>.NativeClassPtr, 100665678);
			BsonProperty.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BsonProperty>.NativeClassPtr, 100665679);
		}

		// Token: 0x0600111E RID: 4382 RVA: 0x00002B3B File Offset: 0x00000D3B
		public BsonProperty(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x0600111F RID: 4383 RVA: 0x000615CC File Offset: 0x0005F7CC
		// (set) Token: 0x06001120 RID: 4384 RVA: 0x00061600 File Offset: 0x0005F800
		public unsafe BsonString field_Private_BsonString_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BsonProperty.NativeFieldInfoPtr_field_Private_BsonString_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BsonString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BsonProperty.NativeFieldInfoPtr_field_Private_BsonString_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x06001121 RID: 4385 RVA: 0x00061628 File Offset: 0x0005F828
		// (set) Token: 0x06001122 RID: 4386 RVA: 0x0006165C File Offset: 0x0005F85C
		public unsafe BsonToken field_Private_BsonToken_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BsonProperty.NativeFieldInfoPtr_field_Private_BsonToken_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BsonToken>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BsonProperty.NativeFieldInfoPtr_field_Private_BsonToken_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000D15 RID: 3349
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_BsonString_0;

		// Token: 0x04000D16 RID: 3350
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_BsonToken_0;

		// Token: 0x04000D17 RID: 3351
		private static readonly IntPtr NativeMethodInfoPtr_set_Name_Public_set_Void_BsonString_0;

		// Token: 0x04000D18 RID: 3352
		private static readonly IntPtr NativeMethodInfoPtr_set_Value_Public_set_Void_BsonToken_0;

		// Token: 0x04000D19 RID: 3353
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
