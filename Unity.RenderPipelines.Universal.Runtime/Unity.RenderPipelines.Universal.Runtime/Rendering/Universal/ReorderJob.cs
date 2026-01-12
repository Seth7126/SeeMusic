using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Unity.Collections;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200014A RID: 330
	public sealed class ReorderJob<T> : ValueType where T : new()
	{
		// Token: 0x060012B7 RID: 4791 RVA: 0x00054A14 File Offset: 0x00052C14
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 736479, RefRangeEnd = 736480, XrefRangeStart = 736479, XrefRangeEnd = 736479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Execute(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReorderJob<T>.NativeMethodInfoPtr_Execute_Public_Virtual_Final_New_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060012B8 RID: 4792 RVA: 0x00054A70 File Offset: 0x00052C70
		// Note: this type is marked as 'beforefieldinit'.
		static ReorderJob()
		{
			Il2CppClassPointerStore<ReorderJob<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "ReorderJob`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReorderJob<T>>.NativeClassPtr);
			ReorderJob<T>.NativeFieldInfoPtr_indices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReorderJob<T>>.NativeClassPtr, "indices");
			ReorderJob<T>.NativeFieldInfoPtr_input = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReorderJob<T>>.NativeClassPtr, "input");
			ReorderJob<T>.NativeFieldInfoPtr_output = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReorderJob<T>>.NativeClassPtr, "output");
			ReorderJob<T>.NativeMethodInfoPtr_Execute_Public_Virtual_Final_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReorderJob<T>>.NativeClassPtr, 100665070);
		}

		// Token: 0x060012B9 RID: 4793 RVA: 0x0001105C File Offset: 0x0000F25C
		public ReorderJob(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060012BA RID: 4794 RVA: 0x00054B2B File Offset: 0x00052D2B
		public ReorderJob()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReorderJob<T>>.NativeClassPtr))
		{
		}

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x060012BB RID: 4795 RVA: 0x00054B40 File Offset: 0x00052D40
		// (set) Token: 0x060012BC RID: 4796 RVA: 0x00054B72 File Offset: 0x00052D72
		public NativeArray<int> indices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReorderJob<T>.NativeFieldInfoPtr_indices);
				return new NativeArray<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReorderJob<T>.NativeFieldInfoPtr_indices), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x060012BD RID: 4797 RVA: 0x00054BA8 File Offset: 0x00052DA8
		// (set) Token: 0x060012BE RID: 4798 RVA: 0x00054BDA File Offset: 0x00052DDA
		public NativeArray<T> input
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReorderJob<T>.NativeFieldInfoPtr_input);
				return new NativeArray<T>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<T>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReorderJob<T>.NativeFieldInfoPtr_input), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<T>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x060012BF RID: 4799 RVA: 0x00054C10 File Offset: 0x00052E10
		// (set) Token: 0x060012C0 RID: 4800 RVA: 0x00054C42 File Offset: 0x00052E42
		public NativeArray<T> output
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReorderJob<T>.NativeFieldInfoPtr_output);
				return new NativeArray<T>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<T>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReorderJob<T>.NativeFieldInfoPtr_output), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<T>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x04000D6F RID: 3439
		private static readonly IntPtr NativeFieldInfoPtr_indices;

		// Token: 0x04000D70 RID: 3440
		private static readonly IntPtr NativeFieldInfoPtr_input;

		// Token: 0x04000D71 RID: 3441
		private static readonly IntPtr NativeFieldInfoPtr_output;

		// Token: 0x04000D72 RID: 3442
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Final_New_Void_Int32_0;
	}
}
