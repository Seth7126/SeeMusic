using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x0200020B RID: 523
	public sealed class ArrayByRefUpdater : ByRefUpdater
	{
		// Token: 0x0600138D RID: 5005 RVA: 0x0006CAC0 File Offset: 0x0006ACC0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 867550, RefRangeEnd = 867551, XrefRangeStart = 867547, XrefRangeEnd = 867550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ArrayByRefUpdater(LocalDefinition array, LocalDefinition index, int argumentIndex)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ArrayByRefUpdater>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(array));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(index));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref argumentIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArrayByRefUpdater.NativeMethodInfoPtr__ctor_Public_Void_LocalDefinition_LocalDefinition_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600138E RID: 5006 RVA: 0x0006CB58 File Offset: 0x0006AD58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 867551, XrefRangeEnd = 867563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Update(InterpretedFrame frame, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArrayByRefUpdater.NativeMethodInfoPtr_Update_Public_Virtual_Void_InterpretedFrame_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600138F RID: 5007 RVA: 0x0006CBCC File Offset: 0x0006ADCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 867563, XrefRangeEnd = 867567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UndefineTemps(InstructionList instructions, LocalVariables locals)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instructions);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(locals);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArrayByRefUpdater.NativeMethodInfoPtr_UndefineTemps_Public_Virtual_Void_InstructionList_LocalVariables_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001390 RID: 5008 RVA: 0x0006CC40 File Offset: 0x0006AE40
		// Note: this type is marked as 'beforefieldinit'.
		static ArrayByRefUpdater()
		{
			Il2CppClassPointerStore<ArrayByRefUpdater>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "ArrayByRefUpdater");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ArrayByRefUpdater>.NativeClassPtr);
			ArrayByRefUpdater.NativeFieldInfoPtr__array = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ArrayByRefUpdater>.NativeClassPtr, "_array");
			ArrayByRefUpdater.NativeFieldInfoPtr__index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ArrayByRefUpdater>.NativeClassPtr, "_index");
			ArrayByRefUpdater.NativeMethodInfoPtr__ctor_Public_Void_LocalDefinition_LocalDefinition_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArrayByRefUpdater>.NativeClassPtr, 100665751);
			ArrayByRefUpdater.NativeMethodInfoPtr_Update_Public_Virtual_Void_InterpretedFrame_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArrayByRefUpdater>.NativeClassPtr, 100665752);
			ArrayByRefUpdater.NativeMethodInfoPtr_UndefineTemps_Public_Virtual_Void_InstructionList_LocalVariables_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArrayByRefUpdater>.NativeClassPtr, 100665753);
		}

		// Token: 0x06001391 RID: 5009 RVA: 0x0006CA58 File Offset: 0x0006AC58
		public ArrayByRefUpdater(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x06001392 RID: 5010 RVA: 0x0006CCD4 File Offset: 0x0006AED4
		// (set) Token: 0x06001393 RID: 5011 RVA: 0x0006CD06 File Offset: 0x0006AF06
		public LocalDefinition _array
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ArrayByRefUpdater.NativeFieldInfoPtr__array);
				return new LocalDefinition(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LocalDefinition>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ArrayByRefUpdater.NativeFieldInfoPtr__array), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<LocalDefinition>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x06001394 RID: 5012 RVA: 0x0006CD3C File Offset: 0x0006AF3C
		// (set) Token: 0x06001395 RID: 5013 RVA: 0x0006CD6E File Offset: 0x0006AF6E
		public LocalDefinition _index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ArrayByRefUpdater.NativeFieldInfoPtr__index);
				return new LocalDefinition(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LocalDefinition>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ArrayByRefUpdater.NativeFieldInfoPtr__index), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<LocalDefinition>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x04000D86 RID: 3462
		private static readonly IntPtr NativeFieldInfoPtr__array;

		// Token: 0x04000D87 RID: 3463
		private static readonly IntPtr NativeFieldInfoPtr__index;

		// Token: 0x04000D88 RID: 3464
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_LocalDefinition_LocalDefinition_Int32_0;

		// Token: 0x04000D89 RID: 3465
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Virtual_Void_InterpretedFrame_Object_0;

		// Token: 0x04000D8A RID: 3466
		private static readonly IntPtr NativeMethodInfoPtr_UndefineTemps_Public_Virtual_Void_InstructionList_LocalVariables_0;
	}
}
