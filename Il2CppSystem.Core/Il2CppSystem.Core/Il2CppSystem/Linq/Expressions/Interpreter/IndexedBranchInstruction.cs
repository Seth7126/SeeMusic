using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x02000160 RID: 352
	public class IndexedBranchInstruction : Instruction
	{
		// Token: 0x06000D28 RID: 3368 RVA: 0x00050580 File Offset: 0x0004E780
		[CallerCount(27)]
		[CachedScanResults(RefRangeStart = 606072, RefRangeEnd = 606099, XrefRangeStart = 606072, XrefRangeEnd = 606099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IndexedBranchInstruction(int labelIndex)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IndexedBranchInstruction>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref labelIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IndexedBranchInstruction.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D29 RID: 3369 RVA: 0x000505E0 File Offset: 0x0004E7E0
		[CallerCount(0)]
		public unsafe RuntimeLabel GetLabel(InterpretedFrame frame)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IndexedBranchInstruction.NativeMethodInfoPtr_GetLabel_Public_RuntimeLabel_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D2A RID: 3370 RVA: 0x00050648 File Offset: 0x0004E848
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861511, XrefRangeEnd = 861519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToDebugString(int instructionIndex, Object cookie, Func<int, int> labelIndexer, IReadOnlyList<Object> objects)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref instructionIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cookie);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(labelIndexer);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objects);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IndexedBranchInstruction.NativeMethodInfoPtr_ToDebugString_Public_Virtual_String_Int32_Object_Func_2_Int32_Int32_IReadOnlyList_1_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000D2B RID: 3371 RVA: 0x000506F8 File Offset: 0x0004E8F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861519, XrefRangeEnd = 861525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IndexedBranchInstruction.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000D2C RID: 3372 RVA: 0x00050750 File Offset: 0x0004E950
		// Note: this type is marked as 'beforefieldinit'.
		static IndexedBranchInstruction()
		{
			Il2CppClassPointerStore<IndexedBranchInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "IndexedBranchInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IndexedBranchInstruction>.NativeClassPtr);
			IndexedBranchInstruction.NativeFieldInfoPtr__labelIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IndexedBranchInstruction>.NativeClassPtr, "_labelIndex");
			IndexedBranchInstruction.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IndexedBranchInstruction>.NativeClassPtr, 100665041);
			IndexedBranchInstruction.NativeMethodInfoPtr_GetLabel_Public_RuntimeLabel_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IndexedBranchInstruction>.NativeClassPtr, 100665042);
			IndexedBranchInstruction.NativeMethodInfoPtr_ToDebugString_Public_Virtual_String_Int32_Object_Func_2_Int32_Int32_IReadOnlyList_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IndexedBranchInstruction>.NativeClassPtr, 100665043);
			IndexedBranchInstruction.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IndexedBranchInstruction>.NativeClassPtr, 100665044);
		}

		// Token: 0x06000D2D RID: 3373 RVA: 0x0004AD90 File Offset: 0x00048F90
		public IndexedBranchInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06000D2E RID: 3374 RVA: 0x000507E4 File Offset: 0x0004E9E4
		// (set) Token: 0x06000D2F RID: 3375 RVA: 0x0005080C File Offset: 0x0004EA0C
		public unsafe int _labelIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IndexedBranchInstruction.NativeFieldInfoPtr__labelIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IndexedBranchInstruction.NativeFieldInfoPtr__labelIndex)) = value;
			}
		}

		// Token: 0x04000994 RID: 2452
		private static readonly IntPtr NativeFieldInfoPtr__labelIndex;

		// Token: 0x04000995 RID: 2453
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04000996 RID: 2454
		private static readonly IntPtr NativeMethodInfoPtr_GetLabel_Public_RuntimeLabel_InterpretedFrame_0;

		// Token: 0x04000997 RID: 2455
		private static readonly IntPtr NativeMethodInfoPtr_ToDebugString_Public_Virtual_String_Int32_Object_Func_2_Int32_Int32_IReadOnlyList_1_Object_0;

		// Token: 0x04000998 RID: 2456
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
