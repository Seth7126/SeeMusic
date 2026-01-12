using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Runtime.Remoting.Messaging;

namespace Il2CppSystem.Runtime.Remoting.Contexts
{
	// Token: 0x0200044E RID: 1102
	public class DynamicPropertyCollection : Object
	{
		// Token: 0x17000C00 RID: 3072
		// (get) Token: 0x06003620 RID: 13856 RVA: 0x0012E4DC File Offset: 0x0012C6DC
		public unsafe bool HasProperties
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1322762, RefRangeEnd = 1322764, XrefRangeStart = 1322762, XrefRangeEnd = 1322762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicPropertyCollection.NativeMethodInfoPtr_get_HasProperties_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003621 RID: 13857 RVA: 0x0012E52C File Offset: 0x0012C72C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1322788, RefRangeEnd = 1322789, XrefRangeStart = 1322764, XrefRangeEnd = 1322788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool RegisterDynamicProperty(IDynamicProperty prop)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(prop);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicPropertyCollection.NativeMethodInfoPtr_RegisterDynamicProperty_Public_Boolean_IDynamicProperty_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003622 RID: 13858 RVA: 0x0012E594 File Offset: 0x0012C794
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1322794, RefRangeEnd = 1322795, XrefRangeStart = 1322789, XrefRangeEnd = 1322794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool UnregisterDynamicProperty(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicPropertyCollection.NativeMethodInfoPtr_UnregisterDynamicProperty_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003623 RID: 13859 RVA: 0x0012E5FC File Offset: 0x0012C7FC
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1322837, RefRangeEnd = 1322849, XrefRangeStart = 1322795, XrefRangeEnd = 1322837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyMessage(bool start, IMessage msg, bool client_site, bool async)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref start;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(msg);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref client_site;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref async;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicPropertyCollection.NativeMethodInfoPtr_NotifyMessage_Public_Void_Boolean_IMessage_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003624 RID: 13860 RVA: 0x0012E690 File Offset: 0x0012C890
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1322856, RefRangeEnd = 1322858, XrefRangeStart = 1322849, XrefRangeEnd = 1322856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int FindProperty(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicPropertyCollection.NativeMethodInfoPtr_FindProperty_Private_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003625 RID: 13861 RVA: 0x0012E6F8 File Offset: 0x0012C8F8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1322865, RefRangeEnd = 1322871, XrefRangeStart = 1322858, XrefRangeEnd = 1322865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DynamicPropertyCollection()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicPropertyCollection>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicPropertyCollection.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003626 RID: 13862 RVA: 0x0012E744 File Offset: 0x0012C944
		// Note: this type is marked as 'beforefieldinit'.
		static DynamicPropertyCollection()
		{
			Il2CppClassPointerStore<DynamicPropertyCollection>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Contexts", "DynamicPropertyCollection");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DynamicPropertyCollection>.NativeClassPtr);
			DynamicPropertyCollection.NativeFieldInfoPtr__properties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicPropertyCollection>.NativeClassPtr, "_properties");
			DynamicPropertyCollection.NativeMethodInfoPtr_get_HasProperties_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicPropertyCollection>.NativeClassPtr, 100670891);
			DynamicPropertyCollection.NativeMethodInfoPtr_RegisterDynamicProperty_Public_Boolean_IDynamicProperty_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicPropertyCollection>.NativeClassPtr, 100670892);
			DynamicPropertyCollection.NativeMethodInfoPtr_UnregisterDynamicProperty_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicPropertyCollection>.NativeClassPtr, 100670893);
			DynamicPropertyCollection.NativeMethodInfoPtr_NotifyMessage_Public_Void_Boolean_IMessage_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicPropertyCollection>.NativeClassPtr, 100670894);
			DynamicPropertyCollection.NativeMethodInfoPtr_FindProperty_Private_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicPropertyCollection>.NativeClassPtr, 100670895);
			DynamicPropertyCollection.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicPropertyCollection>.NativeClassPtr, 100670896);
		}

		// Token: 0x06003627 RID: 13863 RVA: 0x0000215C File Offset: 0x0000035C
		public DynamicPropertyCollection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000BFF RID: 3071
		// (get) Token: 0x06003628 RID: 13864 RVA: 0x0012E800 File Offset: 0x0012CA00
		// (set) Token: 0x06003629 RID: 13865 RVA: 0x0012E834 File Offset: 0x0012CA34
		public unsafe ArrayList _properties
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicPropertyCollection.NativeFieldInfoPtr__properties);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicPropertyCollection.NativeFieldInfoPtr__properties), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002F09 RID: 12041
		private static readonly IntPtr NativeFieldInfoPtr__properties;

		// Token: 0x04002F0A RID: 12042
		private static readonly IntPtr NativeMethodInfoPtr_get_HasProperties_Public_get_Boolean_0;

		// Token: 0x04002F0B RID: 12043
		private static readonly IntPtr NativeMethodInfoPtr_RegisterDynamicProperty_Public_Boolean_IDynamicProperty_0;

		// Token: 0x04002F0C RID: 12044
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterDynamicProperty_Public_Boolean_String_0;

		// Token: 0x04002F0D RID: 12045
		private static readonly IntPtr NativeMethodInfoPtr_NotifyMessage_Public_Void_Boolean_IMessage_Boolean_Boolean_0;

		// Token: 0x04002F0E RID: 12046
		private static readonly IntPtr NativeMethodInfoPtr_FindProperty_Private_Int32_String_0;

		// Token: 0x04002F0F RID: 12047
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200044F RID: 1103
		public class DynamicPropertyReg : Object
		{
			// Token: 0x0600362A RID: 13866 RVA: 0x0012E85C File Offset: 0x0012CA5C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DynamicPropertyReg()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicPropertyCollection.DynamicPropertyReg>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicPropertyCollection.DynamicPropertyReg.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600362B RID: 13867 RVA: 0x0012E8A8 File Offset: 0x0012CAA8
			// Note: this type is marked as 'beforefieldinit'.
			static DynamicPropertyReg()
			{
				Il2CppClassPointerStore<DynamicPropertyCollection.DynamicPropertyReg>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DynamicPropertyCollection>.NativeClassPtr, "DynamicPropertyReg");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DynamicPropertyCollection.DynamicPropertyReg>.NativeClassPtr);
				DynamicPropertyCollection.DynamicPropertyReg.NativeFieldInfoPtr_Property = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicPropertyCollection.DynamicPropertyReg>.NativeClassPtr, "Property");
				DynamicPropertyCollection.DynamicPropertyReg.NativeFieldInfoPtr_Sink = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicPropertyCollection.DynamicPropertyReg>.NativeClassPtr, "Sink");
				DynamicPropertyCollection.DynamicPropertyReg.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicPropertyCollection.DynamicPropertyReg>.NativeClassPtr, 100670897);
			}

			// Token: 0x0600362C RID: 13868 RVA: 0x0000215C File Offset: 0x0000035C
			public DynamicPropertyReg(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000C01 RID: 3073
			// (get) Token: 0x0600362D RID: 13869 RVA: 0x0012E910 File Offset: 0x0012CB10
			// (set) Token: 0x0600362E RID: 13870 RVA: 0x0012E944 File Offset: 0x0012CB44
			public unsafe IDynamicProperty Property
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicPropertyCollection.DynamicPropertyReg.NativeFieldInfoPtr_Property);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDynamicProperty>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicPropertyCollection.DynamicPropertyReg.NativeFieldInfoPtr_Property), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000C02 RID: 3074
			// (get) Token: 0x0600362F RID: 13871 RVA: 0x0012E96C File Offset: 0x0012CB6C
			// (set) Token: 0x06003630 RID: 13872 RVA: 0x0012E9A0 File Offset: 0x0012CBA0
			public unsafe IDynamicMessageSink Sink
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicPropertyCollection.DynamicPropertyReg.NativeFieldInfoPtr_Sink);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDynamicMessageSink>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicPropertyCollection.DynamicPropertyReg.NativeFieldInfoPtr_Sink), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04002F10 RID: 12048
			private static readonly IntPtr NativeFieldInfoPtr_Property;

			// Token: 0x04002F11 RID: 12049
			private static readonly IntPtr NativeFieldInfoPtr_Sink;

			// Token: 0x04002F12 RID: 12050
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
