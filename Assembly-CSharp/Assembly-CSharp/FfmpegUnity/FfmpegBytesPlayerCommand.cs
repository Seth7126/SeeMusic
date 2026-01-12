using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;

namespace FfmpegUnity
{
	// Token: 0x0200043B RID: 1083
	public class FfmpegBytesPlayerCommand : FfmpegPlayerCommand
	{
		// Token: 0x0600C488 RID: 50312 RVA: 0x0040F908 File Offset: 0x0040DB08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466435, XrefRangeEnd = 466437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_0(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600C489 RID: 50313 RVA: 0x0040F984 File Offset: 0x0040DB84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466437, XrefRangeEnd = 466447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Method_Protected_Virtual_Void_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600C48A RID: 50314 RVA: 0x0040F9D4 File Offset: 0x0040DBD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466447, XrefRangeEnd = 466449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_1(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600C48B RID: 50315 RVA: 0x0040FA50 File Offset: 0x0040DC50
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 466455, RefRangeEnd = 466458, XrefRangeStart = 466449, XrefRangeEnd = 466455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_0(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600C48C RID: 50316 RVA: 0x0040FAD0 File Offset: 0x0040DCD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466458, XrefRangeEnd = 466463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe IEnumerator Method_Private_IEnumerator_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600C48D RID: 50317 RVA: 0x0040FB28 File Offset: 0x0040DD28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466463, XrefRangeEnd = 466471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_0(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600C48E RID: 50318 RVA: 0x0040FB94 File Offset: 0x0040DD94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466471, XrefRangeEnd = 466476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe IEnumerator Method_Private_IEnumerator_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600C48F RID: 50319 RVA: 0x0040FBEC File Offset: 0x0040DDEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466476, XrefRangeEnd = 466481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe IEnumerator Method_Private_IEnumerator_PDM_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600C490 RID: 50320 RVA: 0x0040FC44 File Offset: 0x0040DE44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466481, XrefRangeEnd = 466487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_0(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600C491 RID: 50321 RVA: 0x0040FCC4 File Offset: 0x0040DEC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466487, XrefRangeEnd = 466493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_1(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600C492 RID: 50322 RVA: 0x0040FD44 File Offset: 0x0040DF44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466493, XrefRangeEnd = 466495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_1(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600C493 RID: 50323 RVA: 0x0040FDB0 File Offset: 0x0040DFB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466495, XrefRangeEnd = 466503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_2(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600C494 RID: 50324 RVA: 0x0040FE1C File Offset: 0x0040E01C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466503, XrefRangeEnd = 466505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_2(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600C495 RID: 50325 RVA: 0x0040FE98 File Offset: 0x0040E098
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466505, XrefRangeEnd = 466513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_3(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600C496 RID: 50326 RVA: 0x0040FF04 File Offset: 0x0040E104
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466513, XrefRangeEnd = 466515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_3(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600C497 RID: 50327 RVA: 0x0040FF80 File Offset: 0x0040E180
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466515, XrefRangeEnd = 466517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void AddInputBytes(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_AddInputBytes_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600C498 RID: 50328 RVA: 0x0040FFEC File Offset: 0x0040E1EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466517, XrefRangeEnd = 466522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe IEnumerator Method_Private_IEnumerator_PDM_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600C499 RID: 50329 RVA: 0x00410044 File Offset: 0x0040E244
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466522, XrefRangeEnd = 466527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FfmpegBytesPlayerCommand()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600C49A RID: 50330 RVA: 0x00410090 File Offset: 0x0040E290
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466527, XrefRangeEnd = 466533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_2(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600C49B RID: 50331 RVA: 0x00410110 File Offset: 0x0040E310
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_4(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600C49C RID: 50332 RVA: 0x0041017C File Offset: 0x0040E37C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466533, XrefRangeEnd = 466541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_5(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600C49D RID: 50333 RVA: 0x004101E8 File Offset: 0x0040E3E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466541, XrefRangeEnd = 466542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool Method_Public_Virtual_Final_New_Boolean_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600C49E RID: 50334 RVA: 0x00410238 File Offset: 0x0040E438
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466542, XrefRangeEnd = 466548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_3(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600C49F RID: 50335 RVA: 0x004102B8 File Offset: 0x0040E4B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466548, XrefRangeEnd = 466550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_4(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600C4A0 RID: 50336 RVA: 0x00410334 File Offset: 0x0040E534
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466550, XrefRangeEnd = 466556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_4(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600C4A1 RID: 50337 RVA: 0x004103B4 File Offset: 0x0040E5B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466556, XrefRangeEnd = 466558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Method_Protected_Virtual_Void_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Protected_Virtual_Void_1), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600C4A2 RID: 50338 RVA: 0x00410404 File Offset: 0x0040E604
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466558, XrefRangeEnd = 466566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_6(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600C4A3 RID: 50339 RVA: 0x00410470 File Offset: 0x0040E670
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466566, XrefRangeEnd = 466568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_5(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600C4A4 RID: 50340 RVA: 0x004104EC File Offset: 0x0040E6EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466568, XrefRangeEnd = 466569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_6(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600C4A5 RID: 50341 RVA: 0x00410568 File Offset: 0x0040E768
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466569, XrefRangeEnd = 466574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe IEnumerator Method_Private_IEnumerator_PDM_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600C4A6 RID: 50342 RVA: 0x004105C0 File Offset: 0x0040E7C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466574, XrefRangeEnd = 466579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe IEnumerator Method_Private_IEnumerator_PDM_5()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600C4A7 RID: 50343 RVA: 0x00410618 File Offset: 0x0040E818
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466579, XrefRangeEnd = 466584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe IEnumerator Method_Private_IEnumerator_PDM_6()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600C4A8 RID: 50344 RVA: 0x00410670 File Offset: 0x0040E870
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466584, XrefRangeEnd = 466585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_7(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600C4A9 RID: 50345 RVA: 0x004106EC File Offset: 0x0040E8EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466585, XrefRangeEnd = 466587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_8(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600C4AA RID: 50346 RVA: 0x00410768 File Offset: 0x0040E968
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466587, XrefRangeEnd = 466592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe IEnumerator Method_Private_IEnumerator_PDM_7()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600C4AB RID: 50347 RVA: 0x004107C0 File Offset: 0x0040E9C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466592, XrefRangeEnd = 466598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_5(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600C4AC RID: 50348 RVA: 0x00410840 File Offset: 0x0040EA40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466598, XrefRangeEnd = 466606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_7(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600C4AD RID: 50349 RVA: 0x004108AC File Offset: 0x0040EAAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466606, XrefRangeEnd = 466612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_6(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600C4AE RID: 50350 RVA: 0x0041092C File Offset: 0x0040EB2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466612, XrefRangeEnd = 466618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_7(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600C4AF RID: 50351 RVA: 0x004109AC File Offset: 0x0040EBAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466618, XrefRangeEnd = 466624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_8(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600C4B0 RID: 50352 RVA: 0x00410A2C File Offset: 0x0040EC2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466624, XrefRangeEnd = 466629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe IEnumerator Method_Private_IEnumerator_PDM_8()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600C4B1 RID: 50353 RVA: 0x00410A84 File Offset: 0x0040EC84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466629, XrefRangeEnd = 466634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe IEnumerator Method_Private_IEnumerator_PDM_9()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600C4B2 RID: 50354 RVA: 0x00410ADC File Offset: 0x0040ECDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466634, XrefRangeEnd = 466639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe IEnumerator Method_Private_IEnumerator_PDM_10()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600C4B3 RID: 50355 RVA: 0x00410B34 File Offset: 0x0040ED34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466639, XrefRangeEnd = 466645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_9(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600C4B4 RID: 50356 RVA: 0x00410BB4 File Offset: 0x0040EDB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466645, XrefRangeEnd = 466646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryAddInputBytes(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_TryAddInputBytes_Public_Boolean_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170025B3 RID: 9651
		// (get) Token: 0x0600C4B5 RID: 50357 RVA: 0x00410C30 File Offset: 0x0040EE30
		public new unsafe virtual bool prop_Boolean_0
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_get_InputBytesIsEmpty_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600C4B6 RID: 50358 RVA: 0x00410C80 File Offset: 0x0040EE80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466646, XrefRangeEnd = 466647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool Method_Public_Virtual_Final_New_Boolean_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600C4B7 RID: 50359 RVA: 0x00410CD0 File Offset: 0x0040EED0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466647, XrefRangeEnd = 466649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_9(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600C4B8 RID: 50360 RVA: 0x00410D4C File Offset: 0x0040EF4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466649, XrefRangeEnd = 466650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_10(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600C4B9 RID: 50361 RVA: 0x00410DC8 File Offset: 0x0040EFC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466650, XrefRangeEnd = 466658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_8(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600C4BA RID: 50362 RVA: 0x00410E34 File Offset: 0x0040F034
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool Method_Public_Virtual_Final_New_Boolean_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600C4BB RID: 50363 RVA: 0x00410E84 File Offset: 0x0040F084
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool Method_Public_Virtual_Final_New_Boolean_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600C4BC RID: 50364 RVA: 0x00410ED4 File Offset: 0x0040F0D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool Method_Public_Virtual_Final_New_Boolean_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600C4BD RID: 50365 RVA: 0x00410F24 File Offset: 0x0040F124
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466658, XrefRangeEnd = 466664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_10(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600C4BE RID: 50366 RVA: 0x00410FA4 File Offset: 0x0040F1A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466664, XrefRangeEnd = 466665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_11(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600C4BF RID: 50367 RVA: 0x00411020 File Offset: 0x0040F220
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466665, XrefRangeEnd = 466673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_9(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600C4C0 RID: 50368 RVA: 0x0041108C File Offset: 0x0040F28C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_10(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600C4C1 RID: 50369 RVA: 0x004110F8 File Offset: 0x0040F2F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466673, XrefRangeEnd = 466678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe IEnumerator Method_Private_IEnumerator_PDM_11()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600C4C2 RID: 50370 RVA: 0x00411150 File Offset: 0x0040F350
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool Method_Public_Virtual_Final_New_Boolean_5()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600C4C3 RID: 50371 RVA: 0x004111A0 File Offset: 0x0040F3A0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 466684, RefRangeEnd = 466686, XrefRangeStart = 466678, XrefRangeEnd = 466684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_1(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600C4C4 RID: 50372 RVA: 0x00411220 File Offset: 0x0040F420
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_11(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600C4C5 RID: 50373 RVA: 0x0041128C File Offset: 0x0040F48C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466686, XrefRangeEnd = 466692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_11(Il2CppStructArray<byte> param_1, int param_2 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600C4C6 RID: 50374 RVA: 0x0041130C File Offset: 0x0040F50C
		// Note: this type is marked as 'beforefieldinit'.
		static FfmpegBytesPlayerCommand()
		{
			Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "FfmpegUnity", "FfmpegBytesPlayerCommand");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr);
			FfmpegBytesPlayerCommand.NativeFieldInfoPtr_InputByteOptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, "InputByteOptions");
			FfmpegBytesPlayerCommand.NativeFieldInfoPtr_field_Private_ObjectPublicAbstractIDisposableInDPLJInStJOLi1ByBoUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, "PHDCDEGLJBD");
			FfmpegBytesPlayerCommand.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_List_1_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, "BHPJNNLALNM");
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694520);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694521);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694522);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694523);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694524);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694525);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694526);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694527);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694528);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694529);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694530);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694531);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694532);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694533);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694534);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_AddInputBytes_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694535);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694536);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694537);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694538);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694539);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694540);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694541);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694542);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694543);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694544);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Protected_Virtual_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694545);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694546);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694547);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694548);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694549);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694550);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694551);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694552);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694553);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694554);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694555);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694556);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694557);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694558);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694559);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694560);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694561);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694562);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694563);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_TryAddInputBytes_Public_Boolean_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694564);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_get_InputBytesIsEmpty_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694565);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694566);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694567);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694568);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694569);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694570);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694571);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694572);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694573);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694574);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694575);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694576);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694577);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694578);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694579);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694580);
			FfmpegBytesPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, 100694581);
		}

		// Token: 0x0600C4C7 RID: 50375 RVA: 0x003C9FFC File Offset: 0x003C81FC
		public FfmpegBytesPlayerCommand(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170025B0 RID: 9648
		// (get) Token: 0x0600C4C8 RID: 50376 RVA: 0x00411850 File Offset: 0x0040FA50
		// (set) Token: 0x0600C4C9 RID: 50377 RVA: 0x00411884 File Offset: 0x0040FA84
		public unsafe Il2CppStringArray InputByteOptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegBytesPlayerCommand.NativeFieldInfoPtr_InputByteOptions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegBytesPlayerCommand.NativeFieldInfoPtr_InputByteOptions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170025B1 RID: 9649
		// (get) Token: 0x0600C4CA RID: 50378 RVA: 0x004118AC File Offset: 0x0040FAAC
		// (set) Token: 0x0600C4CB RID: 50379 RVA: 0x004118E0 File Offset: 0x0040FAE0
		public unsafe ObjectPublicAbstractIDisposableInDPLJInStJOLi1ByBoUnique field_Private_ObjectPublicAbstractIDisposableInDPLJInStJOLi1ByBoUnique_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegBytesPlayerCommand.NativeFieldInfoPtr_field_Private_ObjectPublicAbstractIDisposableInDPLJInStJOLi1ByBoUnique_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPublicAbstractIDisposableInDPLJInStJOLi1ByBoUnique>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegBytesPlayerCommand.NativeFieldInfoPtr_field_Private_ObjectPublicAbstractIDisposableInDPLJInStJOLi1ByBoUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170025B2 RID: 9650
		// (get) Token: 0x0600C4CC RID: 50380 RVA: 0x00411908 File Offset: 0x0040FB08
		// (set) Token: 0x0600C4CD RID: 50381 RVA: 0x0041193C File Offset: 0x0040FB3C
		public unsafe Il2CppReferenceArray<List<Il2CppStructArray<byte>>> field_Private_Il2CppReferenceArray_1_List_1_Il2CppStructArray_1_Byte_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegBytesPlayerCommand.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_List_1_Il2CppStructArray_1_Byte_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<List<Il2CppStructArray<byte>>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegBytesPlayerCommand.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_List_1_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009F8D RID: 40845
		private static readonly IntPtr NativeFieldInfoPtr_InputByteOptions;

		// Token: 0x04009F8E RID: 40846
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ObjectPublicAbstractIDisposableInDPLJInStJOLi1ByBoUnique_0;

		// Token: 0x04009F8F RID: 40847
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_List_1_Il2CppStructArray_1_Byte_0;

		// Token: 0x04009F90 RID: 40848
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_0;

		// Token: 0x04009F91 RID: 40849
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_Void_0;

		// Token: 0x04009F92 RID: 40850
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_1;

		// Token: 0x04009F93 RID: 40851
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04009F94 RID: 40852
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_0;

		// Token: 0x04009F95 RID: 40853
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04009F96 RID: 40854
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_1;

		// Token: 0x04009F97 RID: 40855
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_2;

		// Token: 0x04009F98 RID: 40856
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_0;

		// Token: 0x04009F99 RID: 40857
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_1;

		// Token: 0x04009F9A RID: 40858
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_1;

		// Token: 0x04009F9B RID: 40859
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_2;

		// Token: 0x04009F9C RID: 40860
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_2;

		// Token: 0x04009F9D RID: 40861
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_3;

		// Token: 0x04009F9E RID: 40862
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_3;

		// Token: 0x04009F9F RID: 40863
		private static readonly IntPtr NativeMethodInfoPtr_AddInputBytes_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_12;

		// Token: 0x04009FA0 RID: 40864
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_3;

		// Token: 0x04009FA1 RID: 40865
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04009FA2 RID: 40866
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_2;

		// Token: 0x04009FA3 RID: 40867
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_4;

		// Token: 0x04009FA4 RID: 40868
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_5;

		// Token: 0x04009FA5 RID: 40869
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x04009FA6 RID: 40870
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_3;

		// Token: 0x04009FA7 RID: 40871
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_4;

		// Token: 0x04009FA8 RID: 40872
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_4;

		// Token: 0x04009FA9 RID: 40873
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_Void_1;

		// Token: 0x04009FAA RID: 40874
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_6;

		// Token: 0x04009FAB RID: 40875
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_5;

		// Token: 0x04009FAC RID: 40876
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_6;

		// Token: 0x04009FAD RID: 40877
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_4;

		// Token: 0x04009FAE RID: 40878
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_5;

		// Token: 0x04009FAF RID: 40879
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_6;

		// Token: 0x04009FB0 RID: 40880
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_7;

		// Token: 0x04009FB1 RID: 40881
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_8;

		// Token: 0x04009FB2 RID: 40882
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_7;

		// Token: 0x04009FB3 RID: 40883
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_5;

		// Token: 0x04009FB4 RID: 40884
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_7;

		// Token: 0x04009FB5 RID: 40885
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_6;

		// Token: 0x04009FB6 RID: 40886
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_7;

		// Token: 0x04009FB7 RID: 40887
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_8;

		// Token: 0x04009FB8 RID: 40888
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_8;

		// Token: 0x04009FB9 RID: 40889
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_9;

		// Token: 0x04009FBA RID: 40890
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_10;

		// Token: 0x04009FBB RID: 40891
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_9;

		// Token: 0x04009FBC RID: 40892
		private static readonly IntPtr NativeMethodInfoPtr_TryAddInputBytes_Public_Boolean_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04009FBD RID: 40893
		private static readonly IntPtr NativeMethodInfoPtr_get_InputBytesIsEmpty_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04009FBE RID: 40894
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_1;

		// Token: 0x04009FBF RID: 40895
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_9;

		// Token: 0x04009FC0 RID: 40896
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_10;

		// Token: 0x04009FC1 RID: 40897
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_8;

		// Token: 0x04009FC2 RID: 40898
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_2;

		// Token: 0x04009FC3 RID: 40899
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_3;

		// Token: 0x04009FC4 RID: 40900
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_4;

		// Token: 0x04009FC5 RID: 40901
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_10;

		// Token: 0x04009FC6 RID: 40902
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_Il2CppStructArray_1_Byte_Int32_PDM_11;

		// Token: 0x04009FC7 RID: 40903
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_9;

		// Token: 0x04009FC8 RID: 40904
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_10;

		// Token: 0x04009FC9 RID: 40905
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_11;

		// Token: 0x04009FCA RID: 40906
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Boolean_5;

		// Token: 0x04009FCB RID: 40907
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_1;

		// Token: 0x04009FCC RID: 40908
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_Il2CppStructArray_1_Byte_Int32_11;

		// Token: 0x04009FCD RID: 40909
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_Il2CppStructArray_1_Byte_Int32_PDM_11;

		// Token: 0x0200043C RID: 1084
		[ObfuscatedName("FfmpegUnity.FfmpegBytesPlayerCommand/IDEIMFMDGMP")]
		public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique : Object
		{
			// Token: 0x0600C4CE RID: 50382 RVA: 0x00411964 File Offset: 0x0040FB64
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600C4CF RID: 50383 RVA: 0x004119C4 File Offset: 0x0040FBC4
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600C4D0 RID: 50384 RVA: 0x00411A08 File Offset: 0x0040FC08
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466333, XrefRangeEnd = 466335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170025B9 RID: 9657
			// (get) Token: 0x0600C4D1 RID: 50385 RVA: 0x00411A58 File Offset: 0x0040FC58
			public unsafe Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600C4D2 RID: 50386 RVA: 0x00411AB0 File Offset: 0x0040FCB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466335, XrefRangeEnd = 466341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170025BA RID: 9658
			// (get) Token: 0x0600C4D3 RID: 50387 RVA: 0x00411AF4 File Offset: 0x0040FCF4
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600C4D4 RID: 50388 RVA: 0x00411B4C File Offset: 0x0040FD4C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique()
			{
				Il2CppClassPointerStore<FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, "IDEIMFMDGMP");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique>.NativeClassPtr);
				FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique>.NativeClassPtr, "<>1__state");
				FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique>.NativeClassPtr, "<>2__current");
				FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique.NativeFieldInfoPtr_field_Public_FfmpegBytesPlayerCommand_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique>.NativeClassPtr, "<>4__this");
				FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique.NativeFieldInfoPtr_inputNo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique>.NativeClassPtr, "inputNo");
				FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique.NativeFieldInfoPtr_bytes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique>.NativeClassPtr, "bytes");
				FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique>.NativeClassPtr, 100694582);
				FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique>.NativeClassPtr, 100694583);
				FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique>.NativeClassPtr, 100694584);
				FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique>.NativeClassPtr, 100694585);
				FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique>.NativeClassPtr, 100694586);
				FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique>.NativeClassPtr, 100694587);
			}

			// Token: 0x0600C4D5 RID: 50389 RVA: 0x00003C40 File Offset: 0x00001E40
			public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170025B4 RID: 9652
			// (get) Token: 0x0600C4D6 RID: 50390 RVA: 0x00411C54 File Offset: 0x0040FE54
			// (set) Token: 0x0600C4D7 RID: 50391 RVA: 0x00411C7C File Offset: 0x0040FE7C
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x170025B5 RID: 9653
			// (get) Token: 0x0600C4D8 RID: 50392 RVA: 0x00411CA0 File Offset: 0x0040FEA0
			// (set) Token: 0x0600C4D9 RID: 50393 RVA: 0x00411CD4 File Offset: 0x0040FED4
			public unsafe Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170025B6 RID: 9654
			// (get) Token: 0x0600C4DA RID: 50394 RVA: 0x00411CFC File Offset: 0x0040FEFC
			// (set) Token: 0x0600C4DB RID: 50395 RVA: 0x00411D30 File Offset: 0x0040FF30
			public unsafe FfmpegBytesPlayerCommand field_Public_FfmpegBytesPlayerCommand_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique.NativeFieldInfoPtr_field_Public_FfmpegBytesPlayerCommand_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FfmpegBytesPlayerCommand>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique.NativeFieldInfoPtr_field_Public_FfmpegBytesPlayerCommand_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170025B7 RID: 9655
			// (get) Token: 0x0600C4DC RID: 50396 RVA: 0x00411D58 File Offset: 0x0040FF58
			// (set) Token: 0x0600C4DD RID: 50397 RVA: 0x00411D80 File Offset: 0x0040FF80
			public unsafe int inputNo
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique.NativeFieldInfoPtr_inputNo);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique.NativeFieldInfoPtr_inputNo)) = value;
				}
			}

			// Token: 0x170025B8 RID: 9656
			// (get) Token: 0x0600C4DE RID: 50398 RVA: 0x00411DA4 File Offset: 0x0040FFA4
			// (set) Token: 0x0600C4DF RID: 50399 RVA: 0x00411DD8 File Offset: 0x0040FFD8
			public unsafe Il2CppStructArray<byte> bytes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique.NativeFieldInfoPtr_bytes);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfinInBybyObObUnique.NativeFieldInfoPtr_bytes), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04009FCE RID: 40910
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04009FCF RID: 40911
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x04009FD0 RID: 40912
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_FfmpegBytesPlayerCommand_0;

			// Token: 0x04009FD1 RID: 40913
			private static readonly IntPtr NativeFieldInfoPtr_inputNo;

			// Token: 0x04009FD2 RID: 40914
			private static readonly IntPtr NativeFieldInfoPtr_bytes;

			// Token: 0x04009FD3 RID: 40915
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04009FD4 RID: 40916
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04009FD5 RID: 40917
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04009FD6 RID: 40918
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04009FD7 RID: 40919
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04009FD8 RID: 40920
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x0200043D RID: 1085
		[ObfuscatedName("FfmpegUnity.FfmpegBytesPlayerCommand/PJJPFOHBKGB")]
		public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique : Object
		{
			// Token: 0x0600C4E0 RID: 50400 RVA: 0x00411E00 File Offset: 0x00410000
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600C4E1 RID: 50401 RVA: 0x00411E60 File Offset: 0x00410060
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600C4E2 RID: 50402 RVA: 0x00411EA4 File Offset: 0x004100A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466341, XrefRangeEnd = 466429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170025C1 RID: 9665
			// (get) Token: 0x0600C4E3 RID: 50403 RVA: 0x00411EF4 File Offset: 0x004100F4
			public unsafe Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600C4E4 RID: 50404 RVA: 0x00411F4C File Offset: 0x0041014C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466429, XrefRangeEnd = 466435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170025C2 RID: 9666
			// (get) Token: 0x0600C4E5 RID: 50405 RVA: 0x00411F90 File Offset: 0x00410190
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600C4E6 RID: 50406 RVA: 0x00411FE8 File Offset: 0x004101E8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique()
			{
				Il2CppClassPointerStore<FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FfmpegBytesPlayerCommand>.NativeClassPtr, "PJJPFOHBKGB");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique>.NativeClassPtr);
				FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique>.NativeClassPtr, "<>1__state");
				FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique>.NativeClassPtr, "<>2__current");
				FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique.NativeFieldInfoPtr_field_Public_FfmpegBytesPlayerCommand_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique>.NativeClassPtr, "<>4__this");
				FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique.NativeFieldInfoPtr__restart_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique>.NativeClassPtr, "<restart>5__2");
				FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique.NativeFieldInfoPtr__loop_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique>.NativeClassPtr, "<loop>5__3");
				FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique.NativeFieldInfoPtr__path_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique>.NativeClassPtr, "<path>5__4");
				FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique>.NativeClassPtr, 100694588);
				FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique>.NativeClassPtr, 100694589);
				FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique>.NativeClassPtr, 100694590);
				FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique>.NativeClassPtr, 100694591);
				FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique>.NativeClassPtr, 100694592);
				FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique>.NativeClassPtr, 100694593);
			}

			// Token: 0x0600C4E7 RID: 50407 RVA: 0x00003C40 File Offset: 0x00001E40
			public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170025BB RID: 9659
			// (get) Token: 0x0600C4E8 RID: 50408 RVA: 0x00412104 File Offset: 0x00410304
			// (set) Token: 0x0600C4E9 RID: 50409 RVA: 0x0041212C File Offset: 0x0041032C
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x170025BC RID: 9660
			// (get) Token: 0x0600C4EA RID: 50410 RVA: 0x00412150 File Offset: 0x00410350
			// (set) Token: 0x0600C4EB RID: 50411 RVA: 0x00412184 File Offset: 0x00410384
			public unsafe Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170025BD RID: 9661
			// (get) Token: 0x0600C4EC RID: 50412 RVA: 0x004121AC File Offset: 0x004103AC
			// (set) Token: 0x0600C4ED RID: 50413 RVA: 0x004121E0 File Offset: 0x004103E0
			public unsafe FfmpegBytesPlayerCommand field_Public_FfmpegBytesPlayerCommand_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique.NativeFieldInfoPtr_field_Public_FfmpegBytesPlayerCommand_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FfmpegBytesPlayerCommand>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique.NativeFieldInfoPtr_field_Public_FfmpegBytesPlayerCommand_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170025BE RID: 9662
			// (get) Token: 0x0600C4EE RID: 50414 RVA: 0x00412208 File Offset: 0x00410408
			// (set) Token: 0x0600C4EF RID: 50415 RVA: 0x00412230 File Offset: 0x00410430
			public unsafe bool _restart_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique.NativeFieldInfoPtr__restart_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique.NativeFieldInfoPtr__restart_5__2)) = value;
				}
			}

			// Token: 0x170025BF RID: 9663
			// (get) Token: 0x0600C4F0 RID: 50416 RVA: 0x00412254 File Offset: 0x00410454
			// (set) Token: 0x0600C4F1 RID: 50417 RVA: 0x0041227C File Offset: 0x0041047C
			public unsafe int _loop_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique.NativeFieldInfoPtr__loop_5__3);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique.NativeFieldInfoPtr__loop_5__3)) = value;
				}
			}

			// Token: 0x170025C0 RID: 9664
			// (get) Token: 0x0600C4F2 RID: 50418 RVA: 0x004122A0 File Offset: 0x004104A0
			// (set) Token: 0x0600C4F3 RID: 50419 RVA: 0x004122C9 File Offset: 0x004104C9
			public unsafe string _path_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique.NativeFieldInfoPtr__path_5__4);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegBytesPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfBoStInObObUnique.NativeFieldInfoPtr__path_5__4), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04009FD9 RID: 40921
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04009FDA RID: 40922
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x04009FDB RID: 40923
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_FfmpegBytesPlayerCommand_0;

			// Token: 0x04009FDC RID: 40924
			private static readonly IntPtr NativeFieldInfoPtr__restart_5__2;

			// Token: 0x04009FDD RID: 40925
			private static readonly IntPtr NativeFieldInfoPtr__loop_5__3;

			// Token: 0x04009FDE RID: 40926
			private static readonly IntPtr NativeFieldInfoPtr__path_5__4;

			// Token: 0x04009FDF RID: 40927
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04009FE0 RID: 40928
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04009FE1 RID: 40929
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04009FE2 RID: 40930
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04009FE3 RID: 40931
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04009FE4 RID: 40932
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
