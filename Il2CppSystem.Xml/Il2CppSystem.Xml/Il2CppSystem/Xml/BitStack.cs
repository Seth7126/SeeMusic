using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml
{
	// Token: 0x0200001A RID: 26
	public class BitStack : Object
	{
		// Token: 0x060001F0 RID: 496 RVA: 0x0000B3C8 File Offset: 0x000095C8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 494273, RefRangeEnd = 494276, XrefRangeStart = 494272, XrefRangeEnd = 494273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BitStack()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BitStack>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitStack.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x0000B414 File Offset: 0x00009614
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 494284, RefRangeEnd = 494287, XrefRangeStart = 494276, XrefRangeEnd = 494284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PushBit(bool bit)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bit;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitStack.NativeMethodInfoPtr_PushBit_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x0000B468 File Offset: 0x00009668
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 494287, RefRangeEnd = 494293, XrefRangeStart = 494287, XrefRangeEnd = 494287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool PopBit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitStack.NativeMethodInfoPtr_PopBit_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x0000B4B8 File Offset: 0x000096B8
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 494293, RefRangeEnd = 494302, XrefRangeStart = 494293, XrefRangeEnd = 494293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool PeekBit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitStack.NativeMethodInfoPtr_PeekBit_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0000B508 File Offset: 0x00009708
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 494302, XrefRangeEnd = 494310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PushCurr()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitStack.NativeMethodInfoPtr_PushCurr_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0000B54C File Offset: 0x0000974C
		[CallerCount(0)]
		public unsafe void PopCurr()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitStack.NativeMethodInfoPtr_PopCurr_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x0000B590 File Offset: 0x00009790
		// Note: this type is marked as 'beforefieldinit'.
		static BitStack()
		{
			Il2CppClassPointerStore<BitStack>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml", "BitStack");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BitStack>.NativeClassPtr);
			BitStack.NativeFieldInfoPtr_bitStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BitStack>.NativeClassPtr, "bitStack");
			BitStack.NativeFieldInfoPtr_stackPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BitStack>.NativeClassPtr, "stackPos");
			BitStack.NativeFieldInfoPtr_curr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BitStack>.NativeClassPtr, "curr");
			BitStack.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitStack>.NativeClassPtr, 100663514);
			BitStack.NativeMethodInfoPtr_PushBit_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitStack>.NativeClassPtr, 100663515);
			BitStack.NativeMethodInfoPtr_PopBit_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitStack>.NativeClassPtr, 100663516);
			BitStack.NativeMethodInfoPtr_PeekBit_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitStack>.NativeClassPtr, 100663517);
			BitStack.NativeMethodInfoPtr_PushCurr_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitStack>.NativeClassPtr, 100663518);
			BitStack.NativeMethodInfoPtr_PopCurr_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitStack>.NativeClassPtr, 100663519);
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x000021EC File Offset: 0x000003EC
		public BitStack(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x0000B674 File Offset: 0x00009874
		// (set) Token: 0x060001F9 RID: 505 RVA: 0x0000B6A8 File Offset: 0x000098A8
		public unsafe Il2CppStructArray<uint> bitStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitStack.NativeFieldInfoPtr_bitStack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitStack.NativeFieldInfoPtr_bitStack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060001FA RID: 506 RVA: 0x0000B6D0 File Offset: 0x000098D0
		// (set) Token: 0x060001FB RID: 507 RVA: 0x0000B6F8 File Offset: 0x000098F8
		public unsafe int stackPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitStack.NativeFieldInfoPtr_stackPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitStack.NativeFieldInfoPtr_stackPos)) = value;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060001FC RID: 508 RVA: 0x0000B71C File Offset: 0x0000991C
		// (set) Token: 0x060001FD RID: 509 RVA: 0x0000B744 File Offset: 0x00009944
		public unsafe uint curr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitStack.NativeFieldInfoPtr_curr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitStack.NativeFieldInfoPtr_curr)) = value;
			}
		}

		// Token: 0x040001A9 RID: 425
		private static readonly IntPtr NativeFieldInfoPtr_bitStack;

		// Token: 0x040001AA RID: 426
		private static readonly IntPtr NativeFieldInfoPtr_stackPos;

		// Token: 0x040001AB RID: 427
		private static readonly IntPtr NativeFieldInfoPtr_curr;

		// Token: 0x040001AC RID: 428
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040001AD RID: 429
		private static readonly IntPtr NativeMethodInfoPtr_PushBit_Public_Void_Boolean_0;

		// Token: 0x040001AE RID: 430
		private static readonly IntPtr NativeMethodInfoPtr_PopBit_Public_Boolean_0;

		// Token: 0x040001AF RID: 431
		private static readonly IntPtr NativeMethodInfoPtr_PeekBit_Public_Boolean_0;

		// Token: 0x040001B0 RID: 432
		private static readonly IntPtr NativeMethodInfoPtr_PushCurr_Private_Void_0;

		// Token: 0x040001B1 RID: 433
		private static readonly IntPtr NativeMethodInfoPtr_PopCurr_Private_Void_0;
	}
}
