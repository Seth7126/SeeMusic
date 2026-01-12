using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace MidiPlayerTK
{
	// Token: 0x020003C1 RID: 961
	public class HiGenAmount : Object
	{
		// Token: 0x17002150 RID: 8528
		// (get) Token: 0x0600AAC3 RID: 43715 RVA: 0x003880E8 File Offset: 0x003862E8
		// (set) Token: 0x0600AAC4 RID: 43716 RVA: 0x00388138 File Offset: 0x00386338
		public unsafe short Sword
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 398939, RefRangeEnd = 398960, XrefRangeStart = 398939, XrefRangeEnd = 398939, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HiGenAmount.NativeMethodInfoPtr_get_Sword_Public_get_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 398960, RefRangeEnd = 398961, XrefRangeStart = 398960, XrefRangeEnd = 398960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HiGenAmount.NativeMethodInfoPtr_set_Sword_Public_set_Void_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17002151 RID: 8529
		// (get) Token: 0x0600AAC5 RID: 43717 RVA: 0x0038818C File Offset: 0x0038638C
		// (set) Token: 0x0600AAC6 RID: 43718 RVA: 0x003881DC File Offset: 0x003863DC
		public unsafe byte Lo
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HiGenAmount.NativeMethodInfoPtr_get_Lo_Public_get_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HiGenAmount.NativeMethodInfoPtr_set_Lo_Public_set_Void_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17002152 RID: 8530
		// (get) Token: 0x0600AAC7 RID: 43719 RVA: 0x00388230 File Offset: 0x00386430
		// (set) Token: 0x0600AAC8 RID: 43720 RVA: 0x00388280 File Offset: 0x00386480
		public unsafe byte Hi
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52573, RefRangeEnd = 52581, XrefRangeStart = 52573, XrefRangeEnd = 52581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HiGenAmount.NativeMethodInfoPtr_get_Hi_Public_get_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HiGenAmount.NativeMethodInfoPtr_set_Hi_Public_set_Void_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600AAC9 RID: 43721 RVA: 0x003882D4 File Offset: 0x003864D4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HiGenAmount()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HiGenAmount>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HiGenAmount.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AACA RID: 43722 RVA: 0x00388320 File Offset: 0x00386520
		// Note: this type is marked as 'beforefieldinit'.
		static HiGenAmount()
		{
			Il2CppClassPointerStore<HiGenAmount>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "HiGenAmount");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HiGenAmount>.NativeClassPtr);
			HiGenAmount.NativeFieldInfoPtr_Uword = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiGenAmount>.NativeClassPtr, "Uword");
			HiGenAmount.NativeMethodInfoPtr_get_Sword_Public_get_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HiGenAmount>.NativeClassPtr, 100690212);
			HiGenAmount.NativeMethodInfoPtr_set_Sword_Public_set_Void_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HiGenAmount>.NativeClassPtr, 100690213);
			HiGenAmount.NativeMethodInfoPtr_get_Lo_Public_get_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HiGenAmount>.NativeClassPtr, 100690214);
			HiGenAmount.NativeMethodInfoPtr_set_Lo_Public_set_Void_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HiGenAmount>.NativeClassPtr, 100690215);
			HiGenAmount.NativeMethodInfoPtr_get_Hi_Public_get_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HiGenAmount>.NativeClassPtr, 100690216);
			HiGenAmount.NativeMethodInfoPtr_set_Hi_Public_set_Void_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HiGenAmount>.NativeClassPtr, 100690217);
			HiGenAmount.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HiGenAmount>.NativeClassPtr, 100690218);
		}

		// Token: 0x0600AACB RID: 43723 RVA: 0x00003C40 File Offset: 0x00001E40
		public HiGenAmount(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700214F RID: 8527
		// (get) Token: 0x0600AACC RID: 43724 RVA: 0x003883F0 File Offset: 0x003865F0
		// (set) Token: 0x0600AACD RID: 43725 RVA: 0x00388418 File Offset: 0x00386618
		public unsafe ushort Uword
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiGenAmount.NativeFieldInfoPtr_Uword);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiGenAmount.NativeFieldInfoPtr_Uword)) = value;
			}
		}

		// Token: 0x04008A2E RID: 35374
		private static readonly IntPtr NativeFieldInfoPtr_Uword;

		// Token: 0x04008A2F RID: 35375
		private static readonly IntPtr NativeMethodInfoPtr_get_Sword_Public_get_Int16_0;

		// Token: 0x04008A30 RID: 35376
		private static readonly IntPtr NativeMethodInfoPtr_set_Sword_Public_set_Void_Int16_0;

		// Token: 0x04008A31 RID: 35377
		private static readonly IntPtr NativeMethodInfoPtr_get_Lo_Public_get_Byte_0;

		// Token: 0x04008A32 RID: 35378
		private static readonly IntPtr NativeMethodInfoPtr_set_Lo_Public_set_Void_Byte_0;

		// Token: 0x04008A33 RID: 35379
		private static readonly IntPtr NativeMethodInfoPtr_get_Hi_Public_get_Byte_0;

		// Token: 0x04008A34 RID: 35380
		private static readonly IntPtr NativeMethodInfoPtr_set_Hi_Public_set_Void_Byte_0;

		// Token: 0x04008A35 RID: 35381
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
