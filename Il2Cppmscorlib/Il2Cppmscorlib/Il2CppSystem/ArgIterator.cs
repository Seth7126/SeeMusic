using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x020001F8 RID: 504
	[StructLayout(2)]
	public struct ArgIterator
	{
		// Token: 0x06001928 RID: 6440 RVA: 0x00099B74 File Offset: 0x00097D74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1281963, XrefRangeEnd = 1281970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object o)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArgIterator.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001929 RID: 6441 RVA: 0x00099BCC File Offset: 0x00097DCC
		[CallerCount(132)]
		[CachedScanResults(RefRangeStart = 34294, RefRangeEnd = 34426, XrefRangeStart = 34294, XrefRangeEnd = 34426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArgIterator.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600192A RID: 6442 RVA: 0x00099C10 File Offset: 0x00097E10
		// Note: this type is marked as 'beforefieldinit'.
		static ArgIterator()
		{
			Il2CppClassPointerStore<ArgIterator>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "ArgIterator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ArgIterator>.NativeClassPtr);
			ArgIterator.NativeFieldInfoPtr_sig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ArgIterator>.NativeClassPtr, "sig");
			ArgIterator.NativeFieldInfoPtr_args = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ArgIterator>.NativeClassPtr, "args");
			ArgIterator.NativeFieldInfoPtr_next_arg = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ArgIterator>.NativeClassPtr, "next_arg");
			ArgIterator.NativeFieldInfoPtr_num_args = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ArgIterator>.NativeClassPtr, "num_args");
			ArgIterator.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArgIterator>.NativeClassPtr, 100667249);
			ArgIterator.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArgIterator>.NativeClassPtr, 100667250);
		}

		// Token: 0x0600192B RID: 6443 RVA: 0x00099CB8 File Offset: 0x00097EB8
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ArgIterator>.NativeClassPtr, ref this));
		}

		// Token: 0x04001770 RID: 6000
		private static readonly IntPtr NativeFieldInfoPtr_sig;

		// Token: 0x04001771 RID: 6001
		private static readonly IntPtr NativeFieldInfoPtr_args;

		// Token: 0x04001772 RID: 6002
		private static readonly IntPtr NativeFieldInfoPtr_next_arg;

		// Token: 0x04001773 RID: 6003
		private static readonly IntPtr NativeFieldInfoPtr_num_args;

		// Token: 0x04001774 RID: 6004
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001775 RID: 6005
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001776 RID: 6006
		[FieldOffset(0)]
		public IntPtr sig;

		// Token: 0x04001777 RID: 6007
		[FieldOffset(8)]
		public IntPtr args;

		// Token: 0x04001778 RID: 6008
		[FieldOffset(16)]
		public int next_arg;

		// Token: 0x04001779 RID: 6009
		[FieldOffset(20)]
		public int num_args;
	}
}
