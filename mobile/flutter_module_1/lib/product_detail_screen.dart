import 'package:flutter/material.dart';

class ProductDetailScreen extends StatelessWidget {
  // รับข้อมูล Map ของสินค้าที่ส่งมาจากหน้าหลัก
  final Map product;

  const ProductDetailScreen({super.key, required this.product});

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('รายละเอียดสินค้า'),
        backgroundColor: Colors.blueAccent,
      ),
      body: Padding(
        padding: const EdgeInsets.all(16.0),
        child: Card(
          elevation: 4,
          shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
          child: Padding(
            padding: const EdgeInsets.all(20.0),
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              mainAxisSize: MainAxisSize.min, // ให้ Card มีขนาดพอดีกับเนื้อหา
              children: [
                _buildDetailRow('ID:', product['id'].toString()),
                const Divider(),
                _buildDetailRow('ชื่อสินค้า:', product['name']?.toString() ?? '-'),
                const Divider(),
                _buildDetailRow('รายละเอียด:', product['description']?.toString() ?? '-'),
                const Divider(),
                _buildDetailRow('ราคา:', '${product['price']?.toString() ?? '-'} บาท'),
                const Divider(),
                _buildDetailRow('คงเหลือ:', '${product['stock']?.toString() ?? '-'} ชิ้น'),
              ],
            ),
          ),
        ),
      ),
    );
  }

  // ฟังก์ชันช่วยสร้าง UI ให้แต่ละบรรทัดดูเป็นระเบียบ
  Widget _buildDetailRow(String label, String value) {
    return Padding(
      padding: const EdgeInsets.symmetric(vertical: 8.0),
      child: Row(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          SizedBox(
            width: 100, // กำหนดความกว้างของหัวข้อ
            child: Text(
              label,
              style: const TextStyle(fontWeight: FontWeight.bold, fontSize: 16),
            ),
          ),
          Expanded(
            child: Text(
              value,
              style: const TextStyle(fontSize: 16),
            ),
          ),
        ],
      ),
    );
  }
}