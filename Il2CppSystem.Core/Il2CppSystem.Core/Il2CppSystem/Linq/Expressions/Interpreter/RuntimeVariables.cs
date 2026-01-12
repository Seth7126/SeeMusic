using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.CompilerServices;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x020002CC RID: 716
	public sealed class RuntimeVariables : Object
	{
		// Token: 0x06001794 RID: 6036 RVA: 0x00085B34 File Offset: 0x00083D34
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RuntimeVariables(Il2CppReferenceArray<IStrongBox> boxes)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RuntimeVariables>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(boxes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeVariables.NativeMethodInfoPtr__ctor_Private_Void_Il2CppReferenceArray_1_IStrongBox_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001795 RID: 6037 RVA: 0x00085B98 File Offset: 0x00083D98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870565, XrefRangeEnd = 870570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRuntimeVariables Create(Il2CppReferenceArray<IStrongBox> boxes)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(boxes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeVariables.NativeMethodInfoPtr_Create_Internal_Static_IRuntimeVariables_Il2CppReferenceArray_1_IStrongBox_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRuntimeVariables>(intPtr3) : null;
			}
		}

		// Token: 0x06001796 RID: 6038 RVA: 0x00085BF8 File Offset: 0x00083DF8
		// Note: this type is marked as 'beforefieldinit'.
		static RuntimeVariables()
		{
			Il2CppClassPointerStore<RuntimeVariables>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "RuntimeVariables");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuntimeVariables>.NativeClassPtr);
			RuntimeVariables.NativeFieldInfoPtr__boxes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeVariables>.NativeClassPtr, "_boxes");
			RuntimeVariables.NativeMethodInfoPtr__ctor_Private_Void_Il2CppReferenceArray_1_IStrongBox_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeVariables>.NativeClassPtr, 100666201);
			RuntimeVariables.NativeMethodInfoPtr_Create_Internal_Static_IRuntimeVariables_Il2CppReferenceArray_1_IStrongBox_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeVariables>.NativeClassPtr, 100666202);
		}

		// Token: 0x06001797 RID: 6039 RVA: 0x00002075 File Offset: 0x00000275
		public RuntimeVariables(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x06001798 RID: 6040 RVA: 0x00085C64 File Offset: 0x00083E64
		// (set) Token: 0x06001799 RID: 6041 RVA: 0x00085C98 File Offset: 0x00083E98
		public unsafe Il2CppReferenceArray<IStrongBox> _boxes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeVariables.NativeFieldInfoPtr__boxes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IStrongBox>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeVariables.NativeFieldInfoPtr__boxes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001005 RID: 4101
		private static readonly IntPtr NativeFieldInfoPtr__boxes;

		// Token: 0x04001006 RID: 4102
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Il2CppReferenceArray_1_IStrongBox_0;

		// Token: 0x04001007 RID: 4103
		private static readonly IntPtr NativeMethodInfoPtr_Create_Internal_Static_IRuntimeVariables_Il2CppReferenceArray_1_IStrongBox_0;
	}
}
