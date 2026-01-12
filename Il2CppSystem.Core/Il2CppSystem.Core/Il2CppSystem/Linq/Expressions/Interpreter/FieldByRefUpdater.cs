using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x0200020C RID: 524
	public sealed class FieldByRefUpdater : ByRefUpdater
	{
		// Token: 0x06001396 RID: 5014 RVA: 0x0006CDA4 File Offset: 0x0006AFA4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 867570, RefRangeEnd = 867572, XrefRangeStart = 867567, XrefRangeEnd = 867570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FieldByRefUpdater(Nullable<LocalDefinition> obj, FieldInfo field, int argumentIndex)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FieldByRefUpdater>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(field);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref argumentIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FieldByRefUpdater.NativeMethodInfoPtr__ctor_Public_Void_Nullable_1_LocalDefinition_FieldInfo_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001397 RID: 5015 RVA: 0x0006CE34 File Offset: 0x0006B034
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 867572, XrefRangeEnd = 867578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FieldByRefUpdater.NativeMethodInfoPtr_Update_Public_Virtual_Void_InterpretedFrame_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001398 RID: 5016 RVA: 0x0006CEA8 File Offset: 0x0006B0A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 867578, XrefRangeEnd = 867582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FieldByRefUpdater.NativeMethodInfoPtr_UndefineTemps_Public_Virtual_Void_InstructionList_LocalVariables_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001399 RID: 5017 RVA: 0x0006CF1C File Offset: 0x0006B11C
		// Note: this type is marked as 'beforefieldinit'.
		static FieldByRefUpdater()
		{
			Il2CppClassPointerStore<FieldByRefUpdater>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "FieldByRefUpdater");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FieldByRefUpdater>.NativeClassPtr);
			FieldByRefUpdater.NativeFieldInfoPtr__object = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FieldByRefUpdater>.NativeClassPtr, "_object");
			FieldByRefUpdater.NativeFieldInfoPtr__field = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FieldByRefUpdater>.NativeClassPtr, "_field");
			FieldByRefUpdater.NativeMethodInfoPtr__ctor_Public_Void_Nullable_1_LocalDefinition_FieldInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldByRefUpdater>.NativeClassPtr, 100665754);
			FieldByRefUpdater.NativeMethodInfoPtr_Update_Public_Virtual_Void_InterpretedFrame_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldByRefUpdater>.NativeClassPtr, 100665755);
			FieldByRefUpdater.NativeMethodInfoPtr_UndefineTemps_Public_Virtual_Void_InstructionList_LocalVariables_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldByRefUpdater>.NativeClassPtr, 100665756);
		}

		// Token: 0x0600139A RID: 5018 RVA: 0x0006CA58 File Offset: 0x0006AC58
		public FieldByRefUpdater(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x0600139B RID: 5019 RVA: 0x0006CFB0 File Offset: 0x0006B1B0
		// (set) Token: 0x0600139C RID: 5020 RVA: 0x0006CFE4 File Offset: 0x0006B1E4
		public unsafe Nullable<LocalDefinition> _object
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FieldByRefUpdater.NativeFieldInfoPtr__object);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<LocalDefinition>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FieldByRefUpdater.NativeFieldInfoPtr__object), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x0600139D RID: 5021 RVA: 0x0006D00C File Offset: 0x0006B20C
		// (set) Token: 0x0600139E RID: 5022 RVA: 0x0006D040 File Offset: 0x0006B240
		public unsafe FieldInfo _field
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FieldByRefUpdater.NativeFieldInfoPtr__field);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FieldInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FieldByRefUpdater.NativeFieldInfoPtr__field), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000D8B RID: 3467
		private static readonly IntPtr NativeFieldInfoPtr__object;

		// Token: 0x04000D8C RID: 3468
		private static readonly IntPtr NativeFieldInfoPtr__field;

		// Token: 0x04000D8D RID: 3469
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Nullable_1_LocalDefinition_FieldInfo_Int32_0;

		// Token: 0x04000D8E RID: 3470
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Virtual_Void_InterpretedFrame_Object_0;

		// Token: 0x04000D8F RID: 3471
		private static readonly IntPtr NativeMethodInfoPtr_UndefineTemps_Public_Virtual_Void_InstructionList_LocalVariables_0;
	}
}
