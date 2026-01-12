using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml
{
	// Token: 0x0200001C RID: 28
	public class ByteStack : Object
	{
		// Token: 0x0600020C RID: 524 RVA: 0x0000B9BC File Offset: 0x00009BBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 494323, XrefRangeEnd = 494328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ByteStack(int growthRate)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ByteStack>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref growthRate;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ByteStack.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600020D RID: 525 RVA: 0x0000BA1C File Offset: 0x00009C1C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 494333, RefRangeEnd = 494337, XrefRangeStart = 494328, XrefRangeEnd = 494333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(byte data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref data;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ByteStack.NativeMethodInfoPtr_Push_Public_Void_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0000BA70 File Offset: 0x00009C70
		[CallerCount(0)]
		public unsafe byte Pop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ByteStack.NativeMethodInfoPtr_Pop_Public_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600020F RID: 527 RVA: 0x0000BAC0 File Offset: 0x00009CC0
		// Note: this type is marked as 'beforefieldinit'.
		static ByteStack()
		{
			Il2CppClassPointerStore<ByteStack>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml", "ByteStack");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ByteStack>.NativeClassPtr);
			ByteStack.NativeFieldInfoPtr_stack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ByteStack>.NativeClassPtr, "stack");
			ByteStack.NativeFieldInfoPtr_growthRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ByteStack>.NativeClassPtr, "growthRate");
			ByteStack.NativeFieldInfoPtr_top = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ByteStack>.NativeClassPtr, "top");
			ByteStack.NativeFieldInfoPtr_size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ByteStack>.NativeClassPtr, "size");
			ByteStack.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ByteStack>.NativeClassPtr, 100663523);
			ByteStack.NativeMethodInfoPtr_Push_Public_Void_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ByteStack>.NativeClassPtr, 100663524);
			ByteStack.NativeMethodInfoPtr_Pop_Public_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ByteStack>.NativeClassPtr, 100663525);
		}

		// Token: 0x06000210 RID: 528 RVA: 0x000021EC File Offset: 0x000003EC
		public ByteStack(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000211 RID: 529 RVA: 0x0000BB7C File Offset: 0x00009D7C
		// (set) Token: 0x06000212 RID: 530 RVA: 0x0000BBB0 File Offset: 0x00009DB0
		public unsafe Il2CppStructArray<byte> stack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ByteStack.NativeFieldInfoPtr_stack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ByteStack.NativeFieldInfoPtr_stack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000213 RID: 531 RVA: 0x0000BBD8 File Offset: 0x00009DD8
		// (set) Token: 0x06000214 RID: 532 RVA: 0x0000BC00 File Offset: 0x00009E00
		public unsafe int growthRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ByteStack.NativeFieldInfoPtr_growthRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ByteStack.NativeFieldInfoPtr_growthRate)) = value;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000215 RID: 533 RVA: 0x0000BC24 File Offset: 0x00009E24
		// (set) Token: 0x06000216 RID: 534 RVA: 0x0000BC4C File Offset: 0x00009E4C
		public unsafe int top
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ByteStack.NativeFieldInfoPtr_top);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ByteStack.NativeFieldInfoPtr_top)) = value;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000217 RID: 535 RVA: 0x0000BC70 File Offset: 0x00009E70
		// (set) Token: 0x06000218 RID: 536 RVA: 0x0000BC98 File Offset: 0x00009E98
		public unsafe int size
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ByteStack.NativeFieldInfoPtr_size);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ByteStack.NativeFieldInfoPtr_size)) = value;
			}
		}

		// Token: 0x040001B9 RID: 441
		private static readonly IntPtr NativeFieldInfoPtr_stack;

		// Token: 0x040001BA RID: 442
		private static readonly IntPtr NativeFieldInfoPtr_growthRate;

		// Token: 0x040001BB RID: 443
		private static readonly IntPtr NativeFieldInfoPtr_top;

		// Token: 0x040001BC RID: 444
		private static readonly IntPtr NativeFieldInfoPtr_size;

		// Token: 0x040001BD RID: 445
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x040001BE RID: 446
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_Byte_0;

		// Token: 0x040001BF RID: 447
		private static readonly IntPtr NativeMethodInfoPtr_Pop_Public_Byte_0;
	}
}
