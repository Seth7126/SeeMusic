using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x020004E9 RID: 1257
	public static class IOUtil : Object
	{
		// Token: 0x06003C54 RID: 15444 RVA: 0x0014C764 File Offset: 0x0014A964
		[CallerCount(0)]
		public unsafe static bool FlagTest(MessageEnum flag, MessageEnum target)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flag;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref target;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IOUtil.NativeMethodInfoPtr_FlagTest_Internal_Static_Boolean_MessageEnum_MessageEnum_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003C55 RID: 15445 RVA: 0x0014C7CC File Offset: 0x0014A9CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1329539, XrefRangeEnd = 1329543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteStringWithCode(string value, __BinaryWriter sout)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sout);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IOUtil.NativeMethodInfoPtr_WriteStringWithCode_Internal_Static_Void_String___BinaryWriter_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003C56 RID: 15446 RVA: 0x0014C830 File Offset: 0x0014AA30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1329543, XrefRangeEnd = 1329558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteWithCode(Type type, Object value, __BinaryWriter sout)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sout);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IOUtil.NativeMethodInfoPtr_WriteWithCode_Internal_Static_Void_Type_Object___BinaryWriter_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003C57 RID: 15447 RVA: 0x0014C8AC File Offset: 0x0014AAAC
		// Note: this type is marked as 'beforefieldinit'.
		static IOUtil()
		{
			Il2CppClassPointerStore<IOUtil>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization.Formatters.Binary", "IOUtil");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IOUtil>.NativeClassPtr);
			IOUtil.NativeMethodInfoPtr_FlagTest_Internal_Static_Boolean_MessageEnum_MessageEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOUtil>.NativeClassPtr, 100671616);
			IOUtil.NativeMethodInfoPtr_WriteStringWithCode_Internal_Static_Void_String___BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOUtil>.NativeClassPtr, 100671617);
			IOUtil.NativeMethodInfoPtr_WriteWithCode_Internal_Static_Void_Type_Object___BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOUtil>.NativeClassPtr, 100671618);
		}

		// Token: 0x06003C58 RID: 15448 RVA: 0x0000215C File Offset: 0x0000035C
		public IOUtil(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400337D RID: 13181
		private static readonly IntPtr NativeMethodInfoPtr_FlagTest_Internal_Static_Boolean_MessageEnum_MessageEnum_0;

		// Token: 0x0400337E RID: 13182
		private static readonly IntPtr NativeMethodInfoPtr_WriteStringWithCode_Internal_Static_Void_String___BinaryWriter_0;

		// Token: 0x0400337F RID: 13183
		private static readonly IntPtr NativeMethodInfoPtr_WriteWithCode_Internal_Static_Void_Type_Object___BinaryWriter_0;
	}
}
