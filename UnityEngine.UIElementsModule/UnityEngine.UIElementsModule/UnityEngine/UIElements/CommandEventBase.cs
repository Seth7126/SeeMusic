using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020001CB RID: 459
	public class CommandEventBase<T> : EventBase<T> where T : CommandEventBase<T>, new()
	{
		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x0600189B RID: 6299 RVA: 0x000746F4 File Offset: 0x000728F4
		// (set) Token: 0x0600189C RID: 6300 RVA: 0x00074740 File Offset: 0x00072940
		public unsafe virtual string commandName
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 648881, RefRangeEnd = 648883, XrefRangeStart = 648878, XrefRangeEnd = 648881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandEventBase<T>.NativeMethodInfoPtr_get_commandName_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandEventBase<T>.NativeMethodInfoPtr_set_commandName_Protected_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600189D RID: 6301 RVA: 0x0007479C File Offset: 0x0007299C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 648805, RefRangeEnd = 648807, XrefRangeStart = 648805, XrefRangeEnd = 648807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CommandEventBase<T>.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600189E RID: 6302 RVA: 0x000747EC File Offset: 0x000729EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 648883, XrefRangeEnd = 648884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void LocalInit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandEventBase<T>.NativeMethodInfoPtr_LocalInit_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600189F RID: 6303 RVA: 0x00074830 File Offset: 0x00072A30
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 648890, RefRangeEnd = 648892, XrefRangeStart = 648884, XrefRangeEnd = 648890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T GetPooled(Event systemEvent)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(systemEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandEventBase<T>.NativeMethodInfoPtr_GetPooled_Public_Static_T_Event_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x060018A0 RID: 6304 RVA: 0x00074888 File Offset: 0x00072A88
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 648899, RefRangeEnd = 648900, XrefRangeStart = 648892, XrefRangeEnd = 648899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T GetPooled(string commandName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(commandName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandEventBase<T>.NativeMethodInfoPtr_GetPooled_Public_Static_T_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x060018A1 RID: 6305 RVA: 0x000748E0 File Offset: 0x00072AE0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 648902, RefRangeEnd = 648904, XrefRangeStart = 648900, XrefRangeEnd = 648902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CommandEventBase()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CommandEventBase<T>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandEventBase<T>.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060018A2 RID: 6306 RVA: 0x0007492C File Offset: 0x00072B2C
		// Note: this type is marked as 'beforefieldinit'.
		static CommandEventBase()
		{
			Il2CppClassPointerStore<CommandEventBase<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "CommandEventBase`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CommandEventBase<T>>.NativeClassPtr);
			CommandEventBase<T>.NativeFieldInfoPtr_m_CommandName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommandEventBase<T>>.NativeClassPtr, "m_CommandName");
			CommandEventBase<T>.NativeMethodInfoPtr_get_commandName_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandEventBase<T>>.NativeClassPtr, 100666082);
			CommandEventBase<T>.NativeMethodInfoPtr_set_commandName_Protected_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandEventBase<T>>.NativeClassPtr, 100666083);
			CommandEventBase<T>.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandEventBase<T>>.NativeClassPtr, 100666084);
			CommandEventBase<T>.NativeMethodInfoPtr_LocalInit_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandEventBase<T>>.NativeClassPtr, 100666085);
			CommandEventBase<T>.NativeMethodInfoPtr_GetPooled_Public_Static_T_Event_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandEventBase<T>>.NativeClassPtr, 100666086);
			CommandEventBase<T>.NativeMethodInfoPtr_GetPooled_Public_Static_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandEventBase<T>>.NativeClassPtr, 100666087);
			CommandEventBase<T>.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandEventBase<T>>.NativeClassPtr, 100666088);
		}

		// Token: 0x060018A3 RID: 6307 RVA: 0x00073A6B File Offset: 0x00071C6B
		public CommandEventBase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x060018A4 RID: 6308 RVA: 0x00074A38 File Offset: 0x00072C38
		// (set) Token: 0x060018A5 RID: 6309 RVA: 0x00074A61 File Offset: 0x00072C61
		public unsafe string m_CommandName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommandEventBase<T>.NativeFieldInfoPtr_m_CommandName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommandEventBase<T>.NativeFieldInfoPtr_m_CommandName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040010C5 RID: 4293
		private static readonly IntPtr NativeFieldInfoPtr_m_CommandName;

		// Token: 0x040010C6 RID: 4294
		private static readonly IntPtr NativeMethodInfoPtr_get_commandName_Public_Virtual_Final_New_get_String_0;

		// Token: 0x040010C7 RID: 4295
		private static readonly IntPtr NativeMethodInfoPtr_set_commandName_Protected_set_Void_String_0;

		// Token: 0x040010C8 RID: 4296
		private static readonly IntPtr NativeMethodInfoPtr_Init_Protected_Virtual_Void_0;

		// Token: 0x040010C9 RID: 4297
		private static readonly IntPtr NativeMethodInfoPtr_LocalInit_Private_Void_0;

		// Token: 0x040010CA RID: 4298
		private static readonly IntPtr NativeMethodInfoPtr_GetPooled_Public_Static_T_Event_0;

		// Token: 0x040010CB RID: 4299
		private static readonly IntPtr NativeMethodInfoPtr_GetPooled_Public_Static_T_String_0;

		// Token: 0x040010CC RID: 4300
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
