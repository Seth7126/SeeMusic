using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.CompilerServices;
using Namotion.Reflection;

namespace NJsonSchema.Infrastructure
{
	// Token: 0x02000042 RID: 66
	public static class XmlObjectExtension : Object
	{
		// Token: 0x060002D9 RID: 729 RVA: 0x0000EF5C File Offset: 0x0000D15C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1073454, RefRangeEnd = 1073455, XrefRangeStart = 1073310, XrefRangeEnd = 1073454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GenerateXmlObjectForType(this JsonSchema schema, Type type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schema);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlObjectExtension.NativeMethodInfoPtr_GenerateXmlObjectForType_Public_Static_Void_JsonSchema_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002DA RID: 730 RVA: 0x0000EFC0 File Offset: 0x0000D1C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1073463, RefRangeEnd = 1073464, XrefRangeStart = 1073455, XrefRangeEnd = 1073463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GenerateXmlObjectForArrayType(this JsonSchema schema)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schema);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlObjectExtension.NativeMethodInfoPtr_GenerateXmlObjectForArrayType_Public_Static_Void_JsonSchema_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002DB RID: 731 RVA: 0x0000F00C File Offset: 0x0000D20C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1073556, RefRangeEnd = 1073557, XrefRangeStart = 1073464, XrefRangeEnd = 1073556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GenerateXmlObjectForItemType(this JsonSchema schema, CachedType type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schema);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlObjectExtension.NativeMethodInfoPtr_GenerateXmlObjectForItemType_Public_Static_Void_JsonSchema_CachedType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002DC RID: 732 RVA: 0x0000F070 File Offset: 0x0000D270
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1074290, RefRangeEnd = 1074291, XrefRangeStart = 1073557, XrefRangeEnd = 1074290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GenerateXmlObjectForProperty(this JsonSchemaProperty propertySchema, ContextualType type, string propertyName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(propertySchema);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(propertyName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlObjectExtension.NativeMethodInfoPtr_GenerateXmlObjectForProperty_Public_Static_Void_JsonSchemaProperty_ContextualType_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002DD RID: 733 RVA: 0x0000F0EC File Offset: 0x0000D2EC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1074300, RefRangeEnd = 1074303, XrefRangeStart = 1074291, XrefRangeEnd = 1074300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GenerateXmlObject(string name, string @namespace, bool wrapped, bool isAttribute, JsonSchema schema)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(@namespace);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref wrapped;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isAttribute;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schema);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlObjectExtension.NativeMethodInfoPtr_GenerateXmlObject_Private_Static_Void_String_String_Boolean_Boolean_JsonSchema_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002DE RID: 734 RVA: 0x0000F18C File Offset: 0x0000D38C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1074333, RefRangeEnd = 1074334, XrefRangeStart = 1074303, XrefRangeEnd = 1074333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetXmlItemName(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlObjectExtension.NativeMethodInfoPtr_GetXmlItemName_Private_Static_String_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060002DF RID: 735 RVA: 0x0000F1E0 File Offset: 0x0000D3E0
		// Note: this type is marked as 'beforefieldinit'.
		static XmlObjectExtension()
		{
			Il2CppClassPointerStore<XmlObjectExtension>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema.Infrastructure", "XmlObjectExtension");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlObjectExtension>.NativeClassPtr);
			XmlObjectExtension.NativeMethodInfoPtr_GenerateXmlObjectForType_Public_Static_Void_JsonSchema_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlObjectExtension>.NativeClassPtr, 100663593);
			XmlObjectExtension.NativeMethodInfoPtr_GenerateXmlObjectForArrayType_Public_Static_Void_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlObjectExtension>.NativeClassPtr, 100663594);
			XmlObjectExtension.NativeMethodInfoPtr_GenerateXmlObjectForItemType_Public_Static_Void_JsonSchema_CachedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlObjectExtension>.NativeClassPtr, 100663595);
			XmlObjectExtension.NativeMethodInfoPtr_GenerateXmlObjectForProperty_Public_Static_Void_JsonSchemaProperty_ContextualType_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlObjectExtension>.NativeClassPtr, 100663596);
			XmlObjectExtension.NativeMethodInfoPtr_GenerateXmlObject_Private_Static_Void_String_String_Boolean_Boolean_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlObjectExtension>.NativeClassPtr, 100663597);
			XmlObjectExtension.NativeMethodInfoPtr_GetXmlItemName_Private_Static_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlObjectExtension>.NativeClassPtr, 100663598);
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00002344 File Offset: 0x00000544
		public XmlObjectExtension(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040001DC RID: 476
		private static readonly IntPtr NativeMethodInfoPtr_GenerateXmlObjectForType_Public_Static_Void_JsonSchema_Type_0;

		// Token: 0x040001DD RID: 477
		private static readonly IntPtr NativeMethodInfoPtr_GenerateXmlObjectForArrayType_Public_Static_Void_JsonSchema_0;

		// Token: 0x040001DE RID: 478
		private static readonly IntPtr NativeMethodInfoPtr_GenerateXmlObjectForItemType_Public_Static_Void_JsonSchema_CachedType_0;

		// Token: 0x040001DF RID: 479
		private static readonly IntPtr NativeMethodInfoPtr_GenerateXmlObjectForProperty_Public_Static_Void_JsonSchemaProperty_ContextualType_String_0;

		// Token: 0x040001E0 RID: 480
		private static readonly IntPtr NativeMethodInfoPtr_GenerateXmlObject_Private_Static_Void_String_String_Boolean_Boolean_JsonSchema_0;

		// Token: 0x040001E1 RID: 481
		private static readonly IntPtr NativeMethodInfoPtr_GetXmlItemName_Private_Static_String_Type_0;

		// Token: 0x02000043 RID: 67
		[ObfuscatedName("NJsonSchema.Infrastructure.XmlObjectExtension/<>o__0")]
		public static class __o__0 : Object
		{
			// Token: 0x060002E1 RID: 737 RVA: 0x0000F288 File Offset: 0x0000D488
			// Note: this type is marked as 'beforefieldinit'.
			static __o__0()
			{
				Il2CppClassPointerStore<XmlObjectExtension.__o__0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlObjectExtension>.NativeClassPtr, "<>o__0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlObjectExtension.__o__0>.NativeClassPtr);
				XmlObjectExtension.__o__0.NativeFieldInfoPtr___p__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__0>.NativeClassPtr, "<>p__0");
				XmlObjectExtension.__o__0.NativeFieldInfoPtr___p__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__0>.NativeClassPtr, "<>p__1");
				XmlObjectExtension.__o__0.NativeFieldInfoPtr___p__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__0>.NativeClassPtr, "<>p__2");
				XmlObjectExtension.__o__0.NativeFieldInfoPtr___p__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__0>.NativeClassPtr, "<>p__3");
				XmlObjectExtension.__o__0.NativeFieldInfoPtr___p__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__0>.NativeClassPtr, "<>p__4");
			}

			// Token: 0x060002E2 RID: 738 RVA: 0x00002344 File Offset: 0x00000544
			public __o__0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000101 RID: 257
			// (get) Token: 0x060002E3 RID: 739 RVA: 0x0000F318 File Offset: 0x0000D518
			// (set) Token: 0x060002E4 RID: 740 RVA: 0x0000F343 File Offset: 0x0000D543
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__0.NativeFieldInfoPtr___p__0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__0.NativeFieldInfoPtr___p__0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000102 RID: 258
			// (get) Token: 0x060002E5 RID: 741 RVA: 0x0000F358 File Offset: 0x0000D558
			// (set) Token: 0x060002E6 RID: 742 RVA: 0x0000F383 File Offset: 0x0000D583
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__0.NativeFieldInfoPtr___p__1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__0.NativeFieldInfoPtr___p__1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000103 RID: 259
			// (get) Token: 0x060002E7 RID: 743 RVA: 0x0000F398 File Offset: 0x0000D598
			// (set) Token: 0x060002E8 RID: 744 RVA: 0x0000F3C3 File Offset: 0x0000D5C3
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__0.NativeFieldInfoPtr___p__2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__0.NativeFieldInfoPtr___p__2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000104 RID: 260
			// (get) Token: 0x060002E9 RID: 745 RVA: 0x0000F3D8 File Offset: 0x0000D5D8
			// (set) Token: 0x060002EA RID: 746 RVA: 0x0000F403 File Offset: 0x0000D603
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__0.NativeFieldInfoPtr___p__3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__0.NativeFieldInfoPtr___p__3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000105 RID: 261
			// (get) Token: 0x060002EB RID: 747 RVA: 0x0000F418 File Offset: 0x0000D618
			// (set) Token: 0x060002EC RID: 748 RVA: 0x0000F443 File Offset: 0x0000D643
			public unsafe static CallSite<Action<CallSite, Type, Object, Object, bool, bool, JsonSchema>> __p__4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__0.NativeFieldInfoPtr___p__4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Action<CallSite, Type, Object, Object, bool, bool, JsonSchema>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__0.NativeFieldInfoPtr___p__4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040001E2 RID: 482
			private static readonly IntPtr NativeFieldInfoPtr___p__0;

			// Token: 0x040001E3 RID: 483
			private static readonly IntPtr NativeFieldInfoPtr___p__1;

			// Token: 0x040001E4 RID: 484
			private static readonly IntPtr NativeFieldInfoPtr___p__2;

			// Token: 0x040001E5 RID: 485
			private static readonly IntPtr NativeFieldInfoPtr___p__3;

			// Token: 0x040001E6 RID: 486
			private static readonly IntPtr NativeFieldInfoPtr___p__4;
		}

		// Token: 0x02000044 RID: 68
		[ObfuscatedName("NJsonSchema.Infrastructure.XmlObjectExtension/<>o__2")]
		public static class __o__2 : Object
		{
			// Token: 0x060002ED RID: 749 RVA: 0x0000F458 File Offset: 0x0000D658
			// Note: this type is marked as 'beforefieldinit'.
			static __o__2()
			{
				Il2CppClassPointerStore<XmlObjectExtension.__o__2>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlObjectExtension>.NativeClassPtr, "<>o__2");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlObjectExtension.__o__2>.NativeClassPtr);
				XmlObjectExtension.__o__2.NativeFieldInfoPtr___p__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__2>.NativeClassPtr, "<>p__0");
				XmlObjectExtension.__o__2.NativeFieldInfoPtr___p__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__2>.NativeClassPtr, "<>p__1");
				XmlObjectExtension.__o__2.NativeFieldInfoPtr___p__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__2>.NativeClassPtr, "<>p__2");
				XmlObjectExtension.__o__2.NativeFieldInfoPtr___p__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__2>.NativeClassPtr, "<>p__3");
			}

			// Token: 0x060002EE RID: 750 RVA: 0x00002344 File Offset: 0x00000544
			public __o__2(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000106 RID: 262
			// (get) Token: 0x060002EF RID: 751 RVA: 0x0000F4D4 File Offset: 0x0000D6D4
			// (set) Token: 0x060002F0 RID: 752 RVA: 0x0000F4FF File Offset: 0x0000D6FF
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__2.NativeFieldInfoPtr___p__0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__2.NativeFieldInfoPtr___p__0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000107 RID: 263
			// (get) Token: 0x060002F1 RID: 753 RVA: 0x0000F514 File Offset: 0x0000D714
			// (set) Token: 0x060002F2 RID: 754 RVA: 0x0000F53F File Offset: 0x0000D73F
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__2.NativeFieldInfoPtr___p__1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__2.NativeFieldInfoPtr___p__1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000108 RID: 264
			// (get) Token: 0x060002F3 RID: 755 RVA: 0x0000F554 File Offset: 0x0000D754
			// (set) Token: 0x060002F4 RID: 756 RVA: 0x0000F57F File Offset: 0x0000D77F
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__2.NativeFieldInfoPtr___p__2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__2.NativeFieldInfoPtr___p__2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000109 RID: 265
			// (get) Token: 0x060002F5 RID: 757 RVA: 0x0000F594 File Offset: 0x0000D794
			// (set) Token: 0x060002F6 RID: 758 RVA: 0x0000F5BF File Offset: 0x0000D7BF
			public unsafe static CallSite<Func<CallSite, Object, string>> __p__3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__2.NativeFieldInfoPtr___p__3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, string>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__2.NativeFieldInfoPtr___p__3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040001E7 RID: 487
			private static readonly IntPtr NativeFieldInfoPtr___p__0;

			// Token: 0x040001E8 RID: 488
			private static readonly IntPtr NativeFieldInfoPtr___p__1;

			// Token: 0x040001E9 RID: 489
			private static readonly IntPtr NativeFieldInfoPtr___p__2;

			// Token: 0x040001EA RID: 490
			private static readonly IntPtr NativeFieldInfoPtr___p__3;
		}

		// Token: 0x02000045 RID: 69
		[ObfuscatedName("NJsonSchema.Infrastructure.XmlObjectExtension/<>o__3")]
		public static class __o__3 : Object
		{
			// Token: 0x060002F7 RID: 759 RVA: 0x0000F5D4 File Offset: 0x0000D7D4
			// Note: this type is marked as 'beforefieldinit'.
			static __o__3()
			{
				Il2CppClassPointerStore<XmlObjectExtension.__o__3>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlObjectExtension>.NativeClassPtr, "<>o__3");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlObjectExtension.__o__3>.NativeClassPtr);
				XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__3>.NativeClassPtr, "<>p__0");
				XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__3>.NativeClassPtr, "<>p__1");
				XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__3>.NativeClassPtr, "<>p__2");
				XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__3>.NativeClassPtr, "<>p__3");
				XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__3>.NativeClassPtr, "<>p__4");
				XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__3>.NativeClassPtr, "<>p__5");
				XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__3>.NativeClassPtr, "<>p__6");
				XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__3>.NativeClassPtr, "<>p__7");
				XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__3>.NativeClassPtr, "<>p__8");
				XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__3>.NativeClassPtr, "<>p__9");
				XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__3>.NativeClassPtr, "<>p__10");
				XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__3>.NativeClassPtr, "<>p__11");
				XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__3>.NativeClassPtr, "<>p__12");
				XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__3>.NativeClassPtr, "<>p__13");
				XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__3>.NativeClassPtr, "<>p__14");
				XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__15 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__3>.NativeClassPtr, "<>p__15");
				XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__3>.NativeClassPtr, "<>p__16");
				XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__17 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__3>.NativeClassPtr, "<>p__17");
				XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__18 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__3>.NativeClassPtr, "<>p__18");
				XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__19 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__3>.NativeClassPtr, "<>p__19");
				XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__20 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__3>.NativeClassPtr, "<>p__20");
				XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__21 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__3>.NativeClassPtr, "<>p__21");
				XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__22 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__3>.NativeClassPtr, "<>p__22");
				XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__23 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__3>.NativeClassPtr, "<>p__23");
				XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__24 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__3>.NativeClassPtr, "<>p__24");
				XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__3>.NativeClassPtr, "<>p__25");
				XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__26 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__3>.NativeClassPtr, "<>p__26");
				XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__27 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__3>.NativeClassPtr, "<>p__27");
				XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__28 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__3>.NativeClassPtr, "<>p__28");
				XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__29 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__3>.NativeClassPtr, "<>p__29");
				XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__30 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__3>.NativeClassPtr, "<>p__30");
				XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__31 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__3>.NativeClassPtr, "<>p__31");
				XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__3>.NativeClassPtr, "<>p__32");
				XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__33 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__3>.NativeClassPtr, "<>p__33");
				XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__34 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlObjectExtension.__o__3>.NativeClassPtr, "<>p__34");
			}

			// Token: 0x060002F8 RID: 760 RVA: 0x00002344 File Offset: 0x00000544
			public __o__3(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700010A RID: 266
			// (get) Token: 0x060002F9 RID: 761 RVA: 0x0000F8BC File Offset: 0x0000DABC
			// (set) Token: 0x060002FA RID: 762 RVA: 0x0000F8E7 File Offset: 0x0000DAE7
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700010B RID: 267
			// (get) Token: 0x060002FB RID: 763 RVA: 0x0000F8FC File Offset: 0x0000DAFC
			// (set) Token: 0x060002FC RID: 764 RVA: 0x0000F927 File Offset: 0x0000DB27
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700010C RID: 268
			// (get) Token: 0x060002FD RID: 765 RVA: 0x0000F93C File Offset: 0x0000DB3C
			// (set) Token: 0x060002FE RID: 766 RVA: 0x0000F967 File Offset: 0x0000DB67
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700010D RID: 269
			// (get) Token: 0x060002FF RID: 767 RVA: 0x0000F97C File Offset: 0x0000DB7C
			// (set) Token: 0x06000300 RID: 768 RVA: 0x0000F9A7 File Offset: 0x0000DBA7
			public unsafe static CallSite<Func<CallSite, Object, string>> __p__3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, string>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700010E RID: 270
			// (get) Token: 0x06000301 RID: 769 RVA: 0x0000F9BC File Offset: 0x0000DBBC
			// (set) Token: 0x06000302 RID: 770 RVA: 0x0000F9E7 File Offset: 0x0000DBE7
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700010F RID: 271
			// (get) Token: 0x06000303 RID: 771 RVA: 0x0000F9FC File Offset: 0x0000DBFC
			// (set) Token: 0x06000304 RID: 772 RVA: 0x0000FA27 File Offset: 0x0000DC27
			public unsafe static CallSite<Func<CallSite, Object, string>> __p__5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, string>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000110 RID: 272
			// (get) Token: 0x06000305 RID: 773 RVA: 0x0000FA3C File Offset: 0x0000DC3C
			// (set) Token: 0x06000306 RID: 774 RVA: 0x0000FA67 File Offset: 0x0000DC67
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000111 RID: 273
			// (get) Token: 0x06000307 RID: 775 RVA: 0x0000FA7C File Offset: 0x0000DC7C
			// (set) Token: 0x06000308 RID: 776 RVA: 0x0000FAA7 File Offset: 0x0000DCA7
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000112 RID: 274
			// (get) Token: 0x06000309 RID: 777 RVA: 0x0000FABC File Offset: 0x0000DCBC
			// (set) Token: 0x0600030A RID: 778 RVA: 0x0000FAE7 File Offset: 0x0000DCE7
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000113 RID: 275
			// (get) Token: 0x0600030B RID: 779 RVA: 0x0000FAFC File Offset: 0x0000DCFC
			// (set) Token: 0x0600030C RID: 780 RVA: 0x0000FB27 File Offset: 0x0000DD27
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000114 RID: 276
			// (get) Token: 0x0600030D RID: 781 RVA: 0x0000FB3C File Offset: 0x0000DD3C
			// (set) Token: 0x0600030E RID: 782 RVA: 0x0000FB67 File Offset: 0x0000DD67
			public unsafe static CallSite<Action<CallSite, Type, Object, Object, bool, bool, JsonSchema>> __p__10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Action<CallSite, Type, Object, Object, bool, bool, JsonSchema>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000115 RID: 277
			// (get) Token: 0x0600030F RID: 783 RVA: 0x0000FB7C File Offset: 0x0000DD7C
			// (set) Token: 0x06000310 RID: 784 RVA: 0x0000FBA7 File Offset: 0x0000DDA7
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000116 RID: 278
			// (get) Token: 0x06000311 RID: 785 RVA: 0x0000FBBC File Offset: 0x0000DDBC
			// (set) Token: 0x06000312 RID: 786 RVA: 0x0000FBE7 File Offset: 0x0000DDE7
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__12
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__12, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__12, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000117 RID: 279
			// (get) Token: 0x06000313 RID: 787 RVA: 0x0000FBFC File Offset: 0x0000DDFC
			// (set) Token: 0x06000314 RID: 788 RVA: 0x0000FC27 File Offset: 0x0000DE27
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000118 RID: 280
			// (get) Token: 0x06000315 RID: 789 RVA: 0x0000FC3C File Offset: 0x0000DE3C
			// (set) Token: 0x06000316 RID: 790 RVA: 0x0000FC67 File Offset: 0x0000DE67
			public unsafe static CallSite<Func<CallSite, Object, string>> __p__14
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__14, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, string>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__14, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000119 RID: 281
			// (get) Token: 0x06000317 RID: 791 RVA: 0x0000FC7C File Offset: 0x0000DE7C
			// (set) Token: 0x06000318 RID: 792 RVA: 0x0000FCA7 File Offset: 0x0000DEA7
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__15
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__15, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__15, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700011A RID: 282
			// (get) Token: 0x06000319 RID: 793 RVA: 0x0000FCBC File Offset: 0x0000DEBC
			// (set) Token: 0x0600031A RID: 794 RVA: 0x0000FCE7 File Offset: 0x0000DEE7
			public unsafe static CallSite<Func<CallSite, Object, string>> __p__16
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__16, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, string>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__16, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700011B RID: 283
			// (get) Token: 0x0600031B RID: 795 RVA: 0x0000FCFC File Offset: 0x0000DEFC
			// (set) Token: 0x0600031C RID: 796 RVA: 0x0000FD27 File Offset: 0x0000DF27
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__17
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__17, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__17, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700011C RID: 284
			// (get) Token: 0x0600031D RID: 797 RVA: 0x0000FD3C File Offset: 0x0000DF3C
			// (set) Token: 0x0600031E RID: 798 RVA: 0x0000FD67 File Offset: 0x0000DF67
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__18
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__18, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__18, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700011D RID: 285
			// (get) Token: 0x0600031F RID: 799 RVA: 0x0000FD7C File Offset: 0x0000DF7C
			// (set) Token: 0x06000320 RID: 800 RVA: 0x0000FDA7 File Offset: 0x0000DFA7
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__19
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__19, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__19, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700011E RID: 286
			// (get) Token: 0x06000321 RID: 801 RVA: 0x0000FDBC File Offset: 0x0000DFBC
			// (set) Token: 0x06000322 RID: 802 RVA: 0x0000FDE7 File Offset: 0x0000DFE7
			public unsafe static CallSite<Func<CallSite, Type, Object, Object>> __p__20
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__20, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Type, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__20, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700011F RID: 287
			// (get) Token: 0x06000323 RID: 803 RVA: 0x0000FDFC File Offset: 0x0000DFFC
			// (set) Token: 0x06000324 RID: 804 RVA: 0x0000FE27 File Offset: 0x0000E027
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__21
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__21, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__21, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000120 RID: 288
			// (get) Token: 0x06000325 RID: 805 RVA: 0x0000FE3C File Offset: 0x0000E03C
			// (set) Token: 0x06000326 RID: 806 RVA: 0x0000FE67 File Offset: 0x0000E067
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__22
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__22, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__22, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000121 RID: 289
			// (get) Token: 0x06000327 RID: 807 RVA: 0x0000FE7C File Offset: 0x0000E07C
			// (set) Token: 0x06000328 RID: 808 RVA: 0x0000FEA7 File Offset: 0x0000E0A7
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__23
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__23, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__23, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000122 RID: 290
			// (get) Token: 0x06000329 RID: 809 RVA: 0x0000FEBC File Offset: 0x0000E0BC
			// (set) Token: 0x0600032A RID: 810 RVA: 0x0000FEE7 File Offset: 0x0000E0E7
			public unsafe static CallSite<Func<CallSite, Object, string>> __p__24
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__24, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, string>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__24, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000123 RID: 291
			// (get) Token: 0x0600032B RID: 811 RVA: 0x0000FEFC File Offset: 0x0000E0FC
			// (set) Token: 0x0600032C RID: 812 RVA: 0x0000FF27 File Offset: 0x0000E127
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__25
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__25, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__25, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000124 RID: 292
			// (get) Token: 0x0600032D RID: 813 RVA: 0x0000FF3C File Offset: 0x0000E13C
			// (set) Token: 0x0600032E RID: 814 RVA: 0x0000FF67 File Offset: 0x0000E167
			public unsafe static CallSite<Func<CallSite, Type, Object, Object>> __p__26
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__26, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Type, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__26, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000125 RID: 293
			// (get) Token: 0x0600032F RID: 815 RVA: 0x0000FF7C File Offset: 0x0000E17C
			// (set) Token: 0x06000330 RID: 816 RVA: 0x0000FFA7 File Offset: 0x0000E1A7
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__27
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__27, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__27, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000126 RID: 294
			// (get) Token: 0x06000331 RID: 817 RVA: 0x0000FFBC File Offset: 0x0000E1BC
			// (set) Token: 0x06000332 RID: 818 RVA: 0x0000FFE7 File Offset: 0x0000E1E7
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__28
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__28, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__28, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000127 RID: 295
			// (get) Token: 0x06000333 RID: 819 RVA: 0x0000FFFC File Offset: 0x0000E1FC
			// (set) Token: 0x06000334 RID: 820 RVA: 0x00010027 File Offset: 0x0000E227
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__29
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__29, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__29, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000128 RID: 296
			// (get) Token: 0x06000335 RID: 821 RVA: 0x0001003C File Offset: 0x0000E23C
			// (set) Token: 0x06000336 RID: 822 RVA: 0x00010067 File Offset: 0x0000E267
			public unsafe static CallSite<Func<CallSite, Object, string>> __p__30
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__30, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, string>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__30, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000129 RID: 297
			// (get) Token: 0x06000337 RID: 823 RVA: 0x0001007C File Offset: 0x0000E27C
			// (set) Token: 0x06000338 RID: 824 RVA: 0x000100A7 File Offset: 0x0000E2A7
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__31
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__31, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__31, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700012A RID: 298
			// (get) Token: 0x06000339 RID: 825 RVA: 0x000100BC File Offset: 0x0000E2BC
			// (set) Token: 0x0600033A RID: 826 RVA: 0x000100E7 File Offset: 0x0000E2E7
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__32
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__32, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__32, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700012B RID: 299
			// (get) Token: 0x0600033B RID: 827 RVA: 0x000100FC File Offset: 0x0000E2FC
			// (set) Token: 0x0600033C RID: 828 RVA: 0x00010127 File Offset: 0x0000E327
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__33
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__33, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__33, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700012C RID: 300
			// (get) Token: 0x0600033D RID: 829 RVA: 0x0001013C File Offset: 0x0000E33C
			// (set) Token: 0x0600033E RID: 830 RVA: 0x00010167 File Offset: 0x0000E367
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__34
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__34, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlObjectExtension.__o__3.NativeFieldInfoPtr___p__34, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040001EB RID: 491
			private static readonly IntPtr NativeFieldInfoPtr___p__0;

			// Token: 0x040001EC RID: 492
			private static readonly IntPtr NativeFieldInfoPtr___p__1;

			// Token: 0x040001ED RID: 493
			private static readonly IntPtr NativeFieldInfoPtr___p__2;

			// Token: 0x040001EE RID: 494
			private static readonly IntPtr NativeFieldInfoPtr___p__3;

			// Token: 0x040001EF RID: 495
			private static readonly IntPtr NativeFieldInfoPtr___p__4;

			// Token: 0x040001F0 RID: 496
			private static readonly IntPtr NativeFieldInfoPtr___p__5;

			// Token: 0x040001F1 RID: 497
			private static readonly IntPtr NativeFieldInfoPtr___p__6;

			// Token: 0x040001F2 RID: 498
			private static readonly IntPtr NativeFieldInfoPtr___p__7;

			// Token: 0x040001F3 RID: 499
			private static readonly IntPtr NativeFieldInfoPtr___p__8;

			// Token: 0x040001F4 RID: 500
			private static readonly IntPtr NativeFieldInfoPtr___p__9;

			// Token: 0x040001F5 RID: 501
			private static readonly IntPtr NativeFieldInfoPtr___p__10;

			// Token: 0x040001F6 RID: 502
			private static readonly IntPtr NativeFieldInfoPtr___p__11;

			// Token: 0x040001F7 RID: 503
			private static readonly IntPtr NativeFieldInfoPtr___p__12;

			// Token: 0x040001F8 RID: 504
			private static readonly IntPtr NativeFieldInfoPtr___p__13;

			// Token: 0x040001F9 RID: 505
			private static readonly IntPtr NativeFieldInfoPtr___p__14;

			// Token: 0x040001FA RID: 506
			private static readonly IntPtr NativeFieldInfoPtr___p__15;

			// Token: 0x040001FB RID: 507
			private static readonly IntPtr NativeFieldInfoPtr___p__16;

			// Token: 0x040001FC RID: 508
			private static readonly IntPtr NativeFieldInfoPtr___p__17;

			// Token: 0x040001FD RID: 509
			private static readonly IntPtr NativeFieldInfoPtr___p__18;

			// Token: 0x040001FE RID: 510
			private static readonly IntPtr NativeFieldInfoPtr___p__19;

			// Token: 0x040001FF RID: 511
			private static readonly IntPtr NativeFieldInfoPtr___p__20;

			// Token: 0x04000200 RID: 512
			private static readonly IntPtr NativeFieldInfoPtr___p__21;

			// Token: 0x04000201 RID: 513
			private static readonly IntPtr NativeFieldInfoPtr___p__22;

			// Token: 0x04000202 RID: 514
			private static readonly IntPtr NativeFieldInfoPtr___p__23;

			// Token: 0x04000203 RID: 515
			private static readonly IntPtr NativeFieldInfoPtr___p__24;

			// Token: 0x04000204 RID: 516
			private static readonly IntPtr NativeFieldInfoPtr___p__25;

			// Token: 0x04000205 RID: 517
			private static readonly IntPtr NativeFieldInfoPtr___p__26;

			// Token: 0x04000206 RID: 518
			private static readonly IntPtr NativeFieldInfoPtr___p__27;

			// Token: 0x04000207 RID: 519
			private static readonly IntPtr NativeFieldInfoPtr___p__28;

			// Token: 0x04000208 RID: 520
			private static readonly IntPtr NativeFieldInfoPtr___p__29;

			// Token: 0x04000209 RID: 521
			private static readonly IntPtr NativeFieldInfoPtr___p__30;

			// Token: 0x0400020A RID: 522
			private static readonly IntPtr NativeFieldInfoPtr___p__31;

			// Token: 0x0400020B RID: 523
			private static readonly IntPtr NativeFieldInfoPtr___p__32;

			// Token: 0x0400020C RID: 524
			private static readonly IntPtr NativeFieldInfoPtr___p__33;

			// Token: 0x0400020D RID: 525
			private static readonly IntPtr NativeFieldInfoPtr___p__34;
		}
	}
}
