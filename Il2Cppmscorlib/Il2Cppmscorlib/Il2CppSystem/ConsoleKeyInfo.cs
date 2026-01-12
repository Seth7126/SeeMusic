using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x0200017B RID: 379
	[Serializable]
	[StructLayout(2)]
	public struct ConsoleKeyInfo
	{
		// Token: 0x06001412 RID: 5138 RVA: 0x0007B0D8 File Offset: 0x000792D8
		[CallerCount(63)]
		[CachedScanResults(RefRangeStart = 1255862, RefRangeEnd = 1255925, XrefRangeStart = 1255862, XrefRangeEnd = 1255862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConsoleKeyInfo(char keyChar, ConsoleKey key, bool shift, bool alt, bool control)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref keyChar;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shift;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref alt;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref control;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConsoleKeyInfo.NativeMethodInfoPtr__ctor_Public_Void_Char_ConsoleKey_Boolean_Boolean_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06001413 RID: 5139 RVA: 0x0007B16C File Offset: 0x0007936C
		public unsafe char KeyChar
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 927463, RefRangeEnd = 927465, XrefRangeStart = 927463, XrefRangeEnd = 927465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConsoleKeyInfo.NativeMethodInfoPtr_get_KeyChar_Public_get_Char_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06001414 RID: 5140 RVA: 0x0007B1B0 File Offset: 0x000793B0
		public unsafe ConsoleKey Key
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConsoleKeyInfo.NativeMethodInfoPtr_get_Key_Public_get_ConsoleKey_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001415 RID: 5141 RVA: 0x0007B1F4 File Offset: 0x000793F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1255925, XrefRangeEnd = 1255928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConsoleKeyInfo.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001416 RID: 5142 RVA: 0x0007B24C File Offset: 0x0007944C
		[CallerCount(0)]
		public unsafe bool Equals(ConsoleKeyInfo obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref obj;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConsoleKeyInfo.NativeMethodInfoPtr_Equals_Public_Boolean_ConsoleKeyInfo_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001417 RID: 5143 RVA: 0x0007B2A0 File Offset: 0x000794A0
		[CallerCount(0)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConsoleKeyInfo.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001418 RID: 5144 RVA: 0x0007B2E4 File Offset: 0x000794E4
		// Note: this type is marked as 'beforefieldinit'.
		static ConsoleKeyInfo()
		{
			Il2CppClassPointerStore<ConsoleKeyInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "ConsoleKeyInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConsoleKeyInfo>.NativeClassPtr);
			ConsoleKeyInfo.NativeFieldInfoPtr__keyChar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConsoleKeyInfo>.NativeClassPtr, "_keyChar");
			ConsoleKeyInfo.NativeFieldInfoPtr__key = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConsoleKeyInfo>.NativeClassPtr, "_key");
			ConsoleKeyInfo.NativeFieldInfoPtr__mods = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConsoleKeyInfo>.NativeClassPtr, "_mods");
			ConsoleKeyInfo.NativeMethodInfoPtr__ctor_Public_Void_Char_ConsoleKey_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConsoleKeyInfo>.NativeClassPtr, 100666465);
			ConsoleKeyInfo.NativeMethodInfoPtr_get_KeyChar_Public_get_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConsoleKeyInfo>.NativeClassPtr, 100666466);
			ConsoleKeyInfo.NativeMethodInfoPtr_get_Key_Public_get_ConsoleKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConsoleKeyInfo>.NativeClassPtr, 100666467);
			ConsoleKeyInfo.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConsoleKeyInfo>.NativeClassPtr, 100666468);
			ConsoleKeyInfo.NativeMethodInfoPtr_Equals_Public_Boolean_ConsoleKeyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConsoleKeyInfo>.NativeClassPtr, 100666469);
			ConsoleKeyInfo.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConsoleKeyInfo>.NativeClassPtr, 100666470);
		}

		// Token: 0x06001419 RID: 5145 RVA: 0x0007B3C8 File Offset: 0x000795C8
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConsoleKeyInfo>.NativeClassPtr, ref this));
		}

		// Token: 0x040012A1 RID: 4769
		private static readonly IntPtr NativeFieldInfoPtr__keyChar;

		// Token: 0x040012A2 RID: 4770
		private static readonly IntPtr NativeFieldInfoPtr__key;

		// Token: 0x040012A3 RID: 4771
		private static readonly IntPtr NativeFieldInfoPtr__mods;

		// Token: 0x040012A4 RID: 4772
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Char_ConsoleKey_Boolean_Boolean_Boolean_0;

		// Token: 0x040012A5 RID: 4773
		private static readonly IntPtr NativeMethodInfoPtr_get_KeyChar_Public_get_Char_0;

		// Token: 0x040012A6 RID: 4774
		private static readonly IntPtr NativeMethodInfoPtr_get_Key_Public_get_ConsoleKey_0;

		// Token: 0x040012A7 RID: 4775
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040012A8 RID: 4776
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Boolean_ConsoleKeyInfo_0;

		// Token: 0x040012A9 RID: 4777
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040012AA RID: 4778
		[FieldOffset(0)]
		public readonly char _keyChar;

		// Token: 0x040012AB RID: 4779
		[FieldOffset(4)]
		public readonly ConsoleKey _key;

		// Token: 0x040012AC RID: 4780
		[FieldOffset(8)]
		public readonly ConsoleModifiers _mods;
	}
}
